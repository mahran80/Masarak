import { Injectable, DestroyRef, inject, signal, computed } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { interval, Subject, Observable, of, throwError } from 'rxjs';
import { catchError, concatMap, filter, tap, throttleTime } from 'rxjs/operators';
import { StudentService } from './student.service';
import { AuthStateService } from '../../../core/services/auth-state-service';
import { 
  SaveStudentExamAnswersResponse,
  StartStudentExamResponse, 
  StudentEntityId,
  StudentExamAnswer, 
} from '../models';

export interface ExamAnswerConflict {
  questionId: StudentEntityId;
  localAnswer: StudentExamAnswer;
  serverAnswer: StudentExamAnswer;
}

interface QueuedSaveRequest {
  onNext: (value: SaveStudentExamAnswersResponse | null) => void;
  onError: (error: unknown) => void;
}

interface PendingDraftEntry {
  questionId: StudentEntityId;
  answerText?: string;
  selectedOptionId?: string;
  revision: string;
}

interface PendingDraftPayload {
  questionIndex: number;
  dirtyAnswers: Record<string, PendingDraftEntry>;
}

const DRAFT_STORAGE_PREFIX = 'masarak_exam_draft';

export interface ExamAttemptState {
  exam: StartStudentExamResponse | null;
  answers: Record<string, StudentExamAnswer>;
  currentQuestionIndex: number;
  isSaving: boolean;
  isExpired: boolean;
  lastSavedAt: Date | null;
  conflicts: Record<string, ExamAnswerConflict>;
}

@Injectable({
  providedIn: 'root'
})
export class ExamAttemptStore {
  private readonly studentService = inject(StudentService);
  private readonly authState = inject(AuthStateService);
  private readonly destroyRef = inject(DestroyRef);

  // State
  private readonly state = signal<ExamAttemptState>({
    exam: null,
    answers: {},
    currentQuestionIndex: 0,
    isSaving: false,
    isExpired: false,
    lastSavedAt: null,
    conflicts: {},
  });

  // Selectors
  readonly exam = computed(() => this.state().exam);
  readonly answers = computed(() => this.state().answers);
  readonly answersList = computed(() => Object.values(this.state().answers));
  readonly currentQuestionIndex = computed(() => this.state().currentQuestionIndex);
  readonly isSaving = computed(() => this.state().isSaving);
  readonly isExpired = computed(() => this.state().isExpired);
  readonly lastSavedAt = computed(() => this.state().lastSavedAt);
  readonly conflicts = computed(() => this.state().conflicts);
  readonly conflictsList = computed(() => Object.values(this.state().conflicts));
  
  readonly currentQuestion = computed(() => {
    const ex = this.exam();
    if (!ex || !ex.questions || ex.questions.length === 0) return null;
    return ex.questions[this.currentQuestionIndex()];
  });

  readonly isFirstQuestion = computed(() => this.currentQuestionIndex() === 0);
  readonly isLastQuestion = computed(() => {
    const ex = this.exam();
    if (!ex || !ex.questions) return true;
    return this.currentQuestionIndex() === ex.questions.length - 1;
  });

  readonly totalQuestions = computed(() => {
    const ex = this.exam();
    return ex?.questions?.length || 0;
  });

  private readonly answeredQuestionIds = computed(() => new Set(
    Object.values(this.answers())
      .filter(answer => Boolean(
        answer.answerText?.trim() || answer.selectedOptionId?.trim() ||
        answer.selectedChoiceIds?.length || answer.file,
      ))
      .map(answer => String(answer.questionId)),
  ));
  readonly answeredQuestionsCount = computed(() => this.answeredQuestionIds().size);

  isQuestionAnswered(questionId: StudentEntityId): boolean {
    return this.answeredQuestionIds().has(String(questionId));
  }

  // Triggers and dirty/revision tracking for serialized auto-save
  private readonly autoSaveTrigger = new Subject<void>();
  private readonly saveQueue$ = new Subject<QueuedSaveRequest>();
  private readonly dirtyQuestionIds = new Set<string>();
  private revisionsByQuestionId: Record<string, string> = {};
  private editVersionByQuestionId: Record<string, number> = {};

  constructor() {
    // Single serialized save queue shared by auto-save and forceSaveNow()
    this.saveQueue$
      .pipe(
        concatMap((req) =>
          this.saveDirtyAnswers().pipe(
            tap({
              next: (res) => req.onNext(res),
              error: (err) => req.onError(err),
            }),
            catchError(() => of(null)),
          ),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();

    // Set up auto-save every 30 seconds if there are changes
    // Or when manually triggered (throttled to avoid spam), serialized via saveQueue$
    this.autoSaveTrigger.pipe(
      throttleTime(5000, undefined, { leading: true, trailing: true }),
      filter(() => !!this.exam()?.studentExamId && !this.isExpired() && this.dirtyQuestionIds.size > 0),
      concatMap(() =>
        this.enqueueSave().pipe(
          catchError(() => of(null)),
        ),
      ),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe();

    // Auto-trigger save every 30 seconds if exam is active and has dirty answers
    interval(30000).pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(() => {
      if (this.exam() && !this.isExpired() && this.dirtyQuestionIds.size > 0) {
        this.autoSaveTrigger.next();
      }
    });
  }

  // Actions
  initExam(exam: StartStudentExamResponse): void {
    const initialAnswers = this.createAnswerMap(exam.savedAnswers || []);
    this.dirtyQuestionIds.clear();
    this.editVersionByQuestionId = {};
    this.revisionsByQuestionId = Object.entries(initialAnswers).reduce<Record<string, string>>(
      (acc, [key, answer]) => {
        acc[key] =
          typeof answer.revision === 'string' && answer.revision.length > 0
            ? answer.revision
            : '0';
        return acc;
      },
      {},
    );

    let restoredQuestionIndex = 0;
    const draft = this.loadPendingDraft(exam);
    if (draft) {
      for (const [key, entry] of Object.entries(draft.dirtyAnswers)) {
        const serverAns = initialAnswers[key];
        const draftAnswer: StudentExamAnswer = {
          questionId: entry.questionId,
          ...(entry.answerText !== undefined ? { answerText: entry.answerText } : {}),
          ...(entry.selectedOptionId !== undefined ? { selectedOptionId: entry.selectedOptionId } : {}),
          revision: entry.revision,
        };

        if (serverAns && this.answersMatch(draftAnswer, serverAns)) {
          continue;
        }

        initialAnswers[key] = serverAns
          ? {
              ...serverAns,
              ...(entry.answerText !== undefined ? { answerText: entry.answerText } : {}),
              ...(entry.selectedOptionId !== undefined ? { selectedOptionId: entry.selectedOptionId } : {}),
              revision: entry.revision,
            }
          : draftAnswer;
        this.dirtyQuestionIds.add(key);
        this.editVersionByQuestionId[key] = 1;
        this.revisionsByQuestionId[key] = entry.revision;
      }

      const totalQuestions = exam.questions?.length ?? 0;
      if (totalQuestions > 0 && Number.isInteger(draft.questionIndex)) {
        restoredQuestionIndex = Math.min(Math.max(draft.questionIndex, 0), totalQuestions - 1);
      }
    }

    this.state.set({
      exam,
      answers: initialAnswers,
      currentQuestionIndex: restoredQuestionIndex,
      isSaving: false,
      isExpired: false,
      lastSavedAt: null,
      conflicts: {},
    });

    this.syncPendingDraft();
  }

  reconcileExam(attempt: StartStudentExamResponse): void {
    const currentAnswers = this.answers();
    const serverAnswersMap = this.createAnswerMap(attempt.savedAnswers || []);
    const mergedAnswers: Record<string, StudentExamAnswer> = {};
    const nextConflicts: Record<string, ExamAnswerConflict> = {};

    for (const [key, serverAns] of Object.entries(serverAnswersMap)) {
      if (typeof serverAns.revision === 'string' && serverAns.revision.length > 0) {
        this.revisionsByQuestionId[key] = serverAns.revision;
      }

      const localAns = currentAnswers[key];
      if (!this.dirtyQuestionIds.has(key) || !localAns) {
        mergedAnswers[key] = serverAns;
        continue;
      }

      if (this.answersMatch(localAns, serverAns)) {
        // Canonical server state matches local dirty intent; acknowledge as persisted
        this.dirtyQuestionIds.delete(key);
        mergedAnswers[key] = serverAns;
      } else {
        // Divergent conflict: preserve local dirty edit and surface conflict for explicit resolution
        mergedAnswers[key] = {
          ...localAns,
          revision: serverAns.revision ?? localAns.revision,
        };
        nextConflicts[key] = {
          questionId: localAns.questionId,
          localAnswer: localAns,
          serverAnswer: serverAns,
        };
      }
    }

    for (const [key, localAns] of Object.entries(currentAnswers)) {
      if (!mergedAnswers[key]) {
        mergedAnswers[key] = localAns;
      }
    }

    const totalQuestions = attempt.questions?.length ?? 0;
    const preservedIndex =
      totalQuestions > 0
        ? Math.min(Math.max(this.currentQuestionIndex(), 0), totalQuestions - 1)
        : 0;

    this.updateState({
      exam: attempt,
      answers: mergedAnswers,
      currentQuestionIndex: preservedIndex,
      isSaving: false,
      conflicts: nextConflicts,
    });
    this.syncPendingDraft();
  }

  markExpired(): void {
    this.updateState({ isExpired: true });
  }

  resolveConflict(questionId: StudentEntityId, choice: 'local' | 'server'): void {
    const key = String(questionId);
    const conflict = this.conflicts()[key];
    if (!conflict) {
      return;
    }

    const nextConflicts = { ...this.conflicts() };
    delete nextConflicts[key];

    if (choice === 'server') {
      this.dirtyQuestionIds.delete(key);
      if (typeof conflict.serverAnswer.revision === 'string' && conflict.serverAnswer.revision.length > 0) {
        this.revisionsByQuestionId[key] = conflict.serverAnswer.revision;
      }
      this.updateState({
        answers: {
          ...this.answers(),
          [key]: conflict.serverAnswer,
        },
        conflicts: nextConflicts,
      });
      this.syncPendingDraft();
    } else {
      this.dirtyQuestionIds.add(key);
      this.editVersionByQuestionId[key] = (this.editVersionByQuestionId[key] ?? 0) + 1;
      const baseRevision =
        typeof conflict.serverAnswer.revision === 'string' && conflict.serverAnswer.revision.length > 0
          ? conflict.serverAnswer.revision
          : this.revisionsByQuestionId[key] ?? '0';
      this.revisionsByQuestionId[key] = baseRevision;

      this.updateState({
        answers: {
          ...this.answers(),
          [key]: {
            ...conflict.localAnswer,
            revision: baseRevision,
          },
        },
        conflicts: nextConflicts,
      });
      this.syncPendingDraft();

      if (!this.isExpired()) {
        this.autoSaveTrigger.next();
      }
    }
  }

  clearExam(): void {
    this.clearPendingDraft(this.exam());
    this.dirtyQuestionIds.clear();
    this.revisionsByQuestionId = {};
    this.editVersionByQuestionId = {};
    this.state.set({
      exam: null,
      answers: {},
      currentQuestionIndex: 0,
      isSaving: false,
      isExpired: false,
      lastSavedAt: null,
      conflicts: {},
    });
  }

  setAnswer(answer: StudentExamAnswer): void {
    const key = String(answer.questionId);
    const knownRevision =
      this.revisionsByQuestionId[key] ??
      (typeof this.answers()[key]?.revision === 'string' ? this.answers()[key]?.revision : undefined) ??
      '0';
    const nextAnswer: StudentExamAnswer = {
      ...answer,
      revision:
        typeof answer.revision === 'string' && answer.revision.length > 0
          ? answer.revision
          : knownRevision,
    };

    this.dirtyQuestionIds.add(key);
    this.editVersionByQuestionId[key] = (this.editVersionByQuestionId[key] ?? 0) + 1;
    
    const nextConflicts = { ...this.conflicts() };
    delete nextConflicts[key];

    this.updateState({
      answers: {
        ...this.answers(),
        [key]: nextAnswer
      },
      conflicts: nextConflicts,
    });
    this.syncPendingDraft();

    // Trigger auto-save only when not expired
    if (!this.isExpired()) {
      this.autoSaveTrigger.next();
    }
  }

  nextQuestion(): void {
    if (!this.isLastQuestion()) {
      this.updateState({ currentQuestionIndex: this.currentQuestionIndex() + 1 });
      this.syncPendingDraft();
    }
  }

  prevQuestion(): void {
    if (!this.isFirstQuestion()) {
      this.updateState({ currentQuestionIndex: this.currentQuestionIndex() - 1 });
      this.syncPendingDraft();
    }
  }

  goToQuestion(index: number): void {
    const total = this.totalQuestions();
    if (index >= 0 && index < total) {
      this.updateState({ currentQuestionIndex: index });
      this.syncPendingDraft();
    }
  }

  forceSaveNow(): Observable<SaveStudentExamAnswersResponse | null> {
    const examId = this.exam()?.studentExamId;
    if (!examId || this.isExpired()) return of(null);
    return this.enqueueSave();
  }

  private enqueueSave(): Observable<SaveStudentExamAnswersResponse | null> {
    return new Observable<SaveStudentExamAnswersResponse | null>((subscriber) => {
      this.saveQueue$.next({
        onNext: (value) => {
          subscriber.next(value);
          subscriber.complete();
        },
        onError: (error) => {
          subscriber.error(error);
        },
      });
    });
  }

  private saveDirtyAnswers(): Observable<SaveStudentExamAnswersResponse | null> {
    const examId = this.exam()?.studentExamId;
    if (!examId || this.isExpired() || this.dirtyQuestionIds.size === 0) {
      return of(null);
    }

    const currentAnswers = this.answers();
    const snapshot = Array.from(this.dirtyQuestionIds)
      .map((key) => {
        const answer = currentAnswers[key];
        if (!answer) {
          return null;
        }
        return {
          key,
          editVersion: this.editVersionByQuestionId[key] ?? 0,
          answer: {
            ...answer,
            revision: this.revisionsByQuestionId[key] ?? answer.revision ?? '0',
          },
        };
      })
      .filter((item): item is NonNullable<typeof item> => item !== null);

    if (snapshot.length === 0) {
      return of(null);
    }

    this.updateState({ isSaving: true });

    return this.studentService
      .saveExamAnswers(examId, { answers: snapshot.map((item) => item.answer) })
      .pipe(
        tap((response) => {
          const returnedRevisions = new Map<string, string>();
          for (const item of response.savedAnswers ?? []) {
            if (typeof item.revision === 'string' && item.revision.length > 0) {
              returnedRevisions.set(String(item.questionId), item.revision);
            }
          }

          const updatedAnswers = { ...this.answers() };
          let answersChanged = false;

          for (const entry of snapshot) {
            const newRevision = returnedRevisions.get(entry.key);
            if (newRevision !== undefined) {
              this.revisionsByQuestionId[entry.key] = newRevision;
              if (updatedAnswers[entry.key]) {
                updatedAnswers[entry.key] = {
                  ...updatedAnswers[entry.key],
                  revision: newRevision,
                };
                answersChanged = true;
              }
            }

            // Only clear dirty flag if no newer edit was queued while in-flight
            if ((this.editVersionByQuestionId[entry.key] ?? 0) === entry.editVersion) {
              this.dirtyQuestionIds.delete(entry.key);
            }
          }

          this.updateState({
            ...(answersChanged ? { answers: updatedAnswers } : {}),
            isSaving: false,
            lastSavedAt: new Date(),
          });
          this.syncPendingDraft();
        }),
        catchError((error) => {
          // Keep error local, do not acknowledge conflicts as saved
          this.updateState({ isSaving: false });
          return throwError(() => error);
        }),
      );
  }

  private updateState(partialState: Partial<ExamAttemptState>): void {
    this.state.update(state => ({ ...state, ...partialState }));
  }

  private createAnswerMap(answers: StudentExamAnswer[]): Record<string, StudentExamAnswer> {
    return answers.reduce<Record<string, StudentExamAnswer>>((map, answer) => {
      map[String(answer.questionId)] = answer;
      return map;
    }, {});
  }

  private answersMatch(a: StudentExamAnswer, b: StudentExamAnswer): boolean {
    const normText = (val?: string) => (val ?? '').trim();
    if (normText(a.answerText) !== normText(b.answerText)) {
      return false;
    }

    const normOption = (val?: string) => (val ?? '').trim();
    if (normOption(a.selectedOptionId) !== normOption(b.selectedOptionId)) {
      return false;
    }

    const aChoices = (a.selectedChoiceIds ?? []).map(String).sort();
    const bChoices = (b.selectedChoiceIds ?? []).map(String).sort();
    if (aChoices.length !== bChoices.length) {
      return false;
    }
    return aChoices.every((val, idx) => val === bChoices[idx]);
  }

  private getDraftStorageKey(exam: StartStudentExamResponse | null): string | null {
    const userId = this.authState.user()?.userId;
    const attemptId = exam?.studentExamId;
    if (userId === undefined || userId === null || attemptId === undefined || attemptId === null) {
      return null;
    }

    const examId = (exam as { examId?: StudentEntityId }).examId ?? attemptId;
    return `${DRAFT_STORAGE_PREFIX}:${userId}:${examId}:${attemptId}`;
  }

  private loadPendingDraft(exam: StartStudentExamResponse): PendingDraftPayload | null {
    const key = this.getDraftStorageKey(exam);
    if (!key) {
      return null;
    }

    try {
      const raw = sessionStorage.getItem(key);
      if (!raw) {
        return null;
      }

      const parsed = JSON.parse(raw) as Partial<PendingDraftPayload>;
      if (!parsed || typeof parsed !== 'object' || !parsed.dirtyAnswers || typeof parsed.dirtyAnswers !== 'object') {
        return null;
      }

      const dirtyAnswers: Record<string, PendingDraftEntry> = {};
      for (const [qKey, entry] of Object.entries(parsed.dirtyAnswers)) {
        if (!entry || typeof entry !== 'object' || entry.questionId === undefined || entry.questionId === null) {
          continue;
        }
        dirtyAnswers[qKey] = {
          questionId: entry.questionId,
          ...(typeof entry.answerText === 'string' ? { answerText: entry.answerText } : {}),
          ...(typeof entry.selectedOptionId === 'string' ? { selectedOptionId: entry.selectedOptionId } : {}),
          revision: typeof entry.revision === 'string' && /^\d+$/.test(entry.revision) ? entry.revision : '0',
        };
      }

      return {
        questionIndex: typeof parsed.questionIndex === 'number' ? parsed.questionIndex : 0,
        dirtyAnswers,
      };
    } catch {
      return null;
    }
  }

  private syncPendingDraft(): void {
    const exam = this.exam();
    const key = this.getDraftStorageKey(exam);
    if (!key) {
      return;
    }

    if (this.dirtyQuestionIds.size === 0) {
      this.clearPendingDraft(exam);
      return;
    }

    const currentAnswers = this.answers();
    const dirtyAnswers: Record<string, PendingDraftEntry> = {};

    for (const qKey of this.dirtyQuestionIds) {
      const answer = currentAnswers[qKey];
      if (!answer) {
        continue;
      }

      const revision = this.revisionsByQuestionId[qKey] ?? answer.revision ?? '0';
      dirtyAnswers[qKey] = {
        questionId: answer.questionId,
        ...(typeof answer.answerText === 'string' ? { answerText: answer.answerText } : {}),
        ...(typeof answer.selectedOptionId === 'string' ? { selectedOptionId: answer.selectedOptionId } : {}),
        revision: /^\d+$/.test(revision) ? revision : '0',
      };
    }

    if (Object.keys(dirtyAnswers).length === 0) {
      this.clearPendingDraft(exam);
      return;
    }

    const payload: PendingDraftPayload = {
      questionIndex: this.currentQuestionIndex(),
      dirtyAnswers,
    };

    try {
      sessionStorage.setItem(key, JSON.stringify(payload));
    } catch {
      // Keep runtime editing functional when sessionStorage is unavailable
    }
  }

  private clearPendingDraft(exam: StartStudentExamResponse | null): void {
    const key = this.getDraftStorageKey(exam);
    if (!key) {
      return;
    }

    try {
      sessionStorage.removeItem(key);
    } catch {
      // Ignore storage unavailability
    }
  }
}
