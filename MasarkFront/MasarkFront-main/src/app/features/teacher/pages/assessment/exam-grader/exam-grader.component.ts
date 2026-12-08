import { BreadcrumbComponent } from '../../../../../shared/components/breadcrumb/breadcrumb.component';
import { IconComponent } from '../../../../../shared/components/icon/icon.component';
import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpErrorResponse } from '@angular/common/http';
import { TeacherAssessmentService } from '../../../services/teacher-assessment.service';
import { ExamGradingReview, PendingAnswer } from '../../../models/teacher-assessment.model';

@Component({
  selector: 'app-exam-grader',
  standalone: true,
  imports: [BreadcrumbComponent, IconComponent, ReactiveFormsModule, RouterLink],
  templateUrl: './exam-grader.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ExamGraderComponent implements OnInit {
  private readonly assessmentService = inject(TeacherAssessmentService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder);

  readonly reviewData = signal<ExamGradingReview | null>(null);
  readonly currentAnswerIndex = signal<number>(0);
  readonly isLoading = signal(true);
  readonly errorMessage = signal<string | null>(null);
  readonly isGrading = signal(false);
  readonly isDownloadingAttachment = signal(false);
  readonly attachmentError = signal<string | null>(null);

  gradeForm!: FormGroup;

  ngOnInit(): void {
    this.gradeForm = this.fb.group({
      marksAwarded: [0, [Validators.required, Validators.min(0)]],
      feedback: ['']
    });

    this.route.paramMap.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(params => {
      const id = Number(params.get('studentExamId'));
      if (id) {
        this.loadReview(id);
      }
    });
  }

  loadReview(studentExamId: number): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);
    this.assessmentService.getStudentExamForReview(studentExamId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => {
          this.reviewData.set(data);
          this.isLoading.set(false);
          this.setFormForCurrentAnswer();
        },
        error: (err: unknown) => {
          const status = err instanceof HttpErrorResponse ? err.status : undefined;
          this.errorMessage.set(status === 403
            ? 'ليس لديك صلاحية لعرض هذه المحاولة.'
            : status === 404 ? 'محاولة الاختبار غير موجودة.' : 'فشل في تحميل بيانات التصحيح.');
          this.isLoading.set(false);
        }
      });
  }

  get currentAnswer(): PendingAnswer | null {
    const data = this.reviewData();
    if (!data || data.pendingAnswers.length === 0) return null;
    return data.pendingAnswers[this.currentAnswerIndex()];
  }

  setFormForCurrentAnswer(): void {
    const answer = this.currentAnswer;
    if (answer) {
      this.gradeForm.patchValue({
        marksAwarded: 0,
        feedback: ''
      });
      
      this.gradeForm.get('marksAwarded')?.setValidators([Validators.required, Validators.min(0), Validators.max(answer.maxMarks)]);
      this.gradeForm.get('marksAwarded')?.updateValueAndValidity();
    }
  }

  submitGrade(): void {
    const answer = this.currentAnswer;
    if (!answer || this.gradeForm.invalid) return;

    this.isGrading.set(true);
    this.assessmentService.gradeStudentAnswer(answer.answerId, this.gradeForm.value)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isGrading.set(false);
          this.moveToNextAnswer();
        },
        error: (err) => {
          this.isGrading.set(false);
          console.error(err);
        }
      });
  }

  moveToNextAnswer(): void {
    const data = this.reviewData();
    if (!data) return;

    this.attachmentError.set(null);
    this.isDownloadingAttachment.set(false);

    const nextIndex = this.currentAnswerIndex() + 1;
    if (nextIndex < data.pendingAnswers.length) {
      this.currentAnswerIndex.set(nextIndex);
      this.setFormForCurrentAnswer();
    } else {
      alert('تم الانتهاء من تصحيح جميع الأسئلة لهذا الطالب.');
      this.router.navigate(['/dashboard/teacher/assessment/grading']);
    }
  }

  downloadAttachment(): void {
    const review = this.reviewData();
    const answer = this.currentAnswer;
    if (!review || !answer || !answer.hasAttachment || this.isDownloadingAttachment()) {
      return;
    }

    this.isDownloadingAttachment.set(true);
    this.attachmentError.set(null);

    this.assessmentService
      .downloadAnswerAttachment(review.studentExamId, answer.answerId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (blob) => {
          const objectUrl = URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = objectUrl;
          link.download = `answer-${answer.answerId}-attachment`;
          link.rel = 'noopener';
          document.body.appendChild(link);
          link.click();
          link.remove();
          setTimeout(() => URL.revokeObjectURL(objectUrl), 1000);
          this.isDownloadingAttachment.set(false);
        },
        error: (err) => {
          this.attachmentError.set('فشل في تحميل المرفق. يرجى المحاولة مرة أخرى.');
          this.isDownloadingAttachment.set(false);
          console.error(err);
        }
      });
  }
}
