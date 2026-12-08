import { StudentCourse } from './student-course.model';
import { StudentEntityId } from './student-id.model';

export type StudentExamStatus =
  | 'Available'
  | 'Started'
  | 'Submitted'
  | 'Completed'
  | 'Expired'
  | string;

export type StudentQuestionType = 'SingleChoice' | 'MultipleChoice' | 'Text' | string;

export interface StudentExam {
  examId: StudentEntityId;
  subjectId?: StudentEntityId;
  title: string;
  description?: string;
  startsAt?: string;
  endsAt?: string;
  durationMinutes?: number;
  questionCount?: number;
  maxScore?: number;
  status?: StudentExamStatus;
}

export interface StudentExamGroup {
  subject: StudentCourse;
  exams: StudentExam[];
}

export interface StudentExamChoice {
  choiceId: StudentEntityId;
  label?: string;
  text: string;
}

export interface StudentExamQuestion {
  questionId: StudentEntityId;
  text: string;
  questionType: StudentQuestionType;
  points?: number;
  choices?: StudentExamChoice[];
}

export interface StartStudentExamResponse {
  studentExamId: StudentEntityId;
  examId: StudentEntityId;
  title?: string;
  startedAt: string;
  expiresAt?: string;
  secondsRemaining?: number;
  questions: StudentExamQuestion[];
  savedAnswers?: StudentExamAnswer[];
}

export interface StudentExamAnswer {
  questionId: StudentEntityId;
  answerText?: string;
  selectedChoiceIds?: StudentEntityId[];
  selectedOptionId?: string;
  revision?: string;
  file?: File | null;
}

export interface SaveStudentExamAnswersRequest {
  answers: StudentExamAnswer[];
}

export interface SaveStudentExamAnswerItemResponse {
  questionId: StudentEntityId;
  revision: string;
  serverNowUtc?: string;
}

export interface SaveStudentExamAnswersResponse {
  studentExamId: StudentEntityId;
  savedAt?: string;
  message?: string;
  savedAnswers?: SaveStudentExamAnswerItemResponse[];
}

export interface StudentExamAnswerResult {
  questionId: number;
  questionText: string;
  yourAnswer?: string;
  correctAnswer?: string;
  marksAwarded: number;
  maxMarks: number;
  gradingStatus: string;
  feedback?: string;
}

export interface StudentExamResult {
  studentExamId: StudentEntityId;
  examId?: StudentEntityId;
  status?: string;
  isReleased?: boolean;
  score: number | null;
  maxScore: number;
  percentage: number | null;
  gradeLetter?: string;
  passed?: boolean;
  submittedAt?: string | null;
  releaseAt?: string | null;
  hasPendingManualGrading?: boolean;
  answers?: StudentExamAnswerResult[];
}

export type SubmitStudentExamResponse = StudentExamResult;

export interface StudentExamGrade {
  studentExamId: StudentEntityId;
  examId: StudentEntityId;
  examTitle: string;
  subjectName: string;
  finalScore: number;
  totalMarks: number;
  percentage: number;
  submittedAt?: string;
  hasPendingManualGrading: boolean;
}
