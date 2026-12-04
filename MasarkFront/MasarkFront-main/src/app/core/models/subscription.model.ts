// ─── Subscription DTOs — mirrors SubscriptionDTOs.cs exactly ────────────────

export type PlanType = 'Monthly' | 'PerSubject' | 'FullCurriculum';
export type SubscriptionStatus = 'Pending' | 'Active' | 'Expired' | 'Cancelled';
export type ActivationMethod = 'Stripe' | 'AdminManual' | 'Cash';

// ─── ENR-01 Hybrid Enrollment States ──────────────────────────────────────────
export type HybridEnrollmentState =
  | 'AdminReview'
  | 'ReadyForCheckout'
  | 'CreatingCheckout'
  | 'AwaitingPayment'
  | 'Confirmed'
  | 'Expired'
  | 'PaidReview'
  | 'Refunded'
  | 'LegacyUnassigned';

export interface PlanDto {
  planId: number;
  name: string;
  description: string | null;
  type: PlanType;
  price: number;
  currency: string;
  durationDays: number;
  maxSubjects: number;
  hasAi: boolean;
  hasLiveClass: boolean;
}

export interface SubscriptionDto {
  subscriptionId: number;
  userId: number;
  userFullName: string;
  planName: string;
  planType: PlanType;
  status: SubscriptionStatus;
  startDate: string;
  endDate: string;
  activationMethod: ActivationMethod;
  adminNote: string | null;
  isStripeManaged: boolean;
}

export interface SubscriptionStatusResponse {
  hasActiveSubscription: boolean;
  activeSubscription: SubscriptionDto | null;
}

export interface InitiateCheckoutRequest {
  planId: number;
  successUrl: string;
  cancelUrl: string;
  subjectIds?: number[];
  childStudentId?: number;
  preferredClassId?: number;
  reviewId?: string;
}

export interface CheckoutResult {
  checkoutUrl: string;
  sessionId: string;
  requestId?: string;
  classId?: number;
  expiresAtUtc?: string;
}

export interface AdminReviewResult {
  requestId: string;
  status: 'AdminReview';
  reasonCode?: string | null;
}

export interface AdminActivateRequest {
  studentUserId: number;
  planId: number;
  note?: string | null;
  subjectIds?: number[] | null;
  preferredClassId?: number | null;
  reviewId?: string | null;
}

export interface AdminCancelRequest {
  reason: string;
}

// ─── ENR-01 Hybrid Checkout & Options DTOs ────────────────────────────────────

export interface CheckoutSubjectOptionDto {
  subjectId: number;
  name: string;
  nameAr?: string | null;
}

export interface SectionTeacherDto {
  subjectId: number;
  teacherName: string;
}

export interface SectionSessionDto {
  sessionId: number;
  subjectId: number;
  scheduledAtUtc: string;
  durationMinutes: number;
  teacherName: string;
}

export interface SectionOptionDto {
  classId: number;
  className: string;
  remainingSeats: number;
  teachers: SectionTeacherDto[];
  sessions: SectionSessionDto[];
}

export interface ReviewSummaryDto {
  requestId: string;
  status: string;
  classId?: number | null;
  className?: string | null;
}

export interface CheckoutOptionsDto {
  academicYear: number;
  subjects: CheckoutSubjectOptionDto[];
  sections: SectionOptionDto[];
  defaultClassId: number | null;
  request: ReviewSummaryDto | null;
}

export interface HybridEnrollmentAdminDto {
  requestId: string | null;
  version: string | null;
  subscriptionId: number | null;
  studentUserId: number;
  studentName: string;
  gradeId: number;
  academicYear: number;
  planId: number;
  subjectIds: number[];
  status: HybridEnrollmentState;
  reasonCode: string | null;
  classId: number | null;
  preferredClassId: number | null;
  updatedAtUtc: string;
}

export interface ResolveHybridEnrollmentRequest {
  requestId?: string | null;
  subscriptionId?: number | null;
  version?: string | null;
  action: 'SelectSection' | 'ConfirmRefund';
  classId?: number | null;
  reason: string;
}

export interface HybridVerifyResult {
  message?: string | null;
  status: string;
  requestId?: string | null;
  classId?: number | null;
}

export interface LinkStudentRequest {
  studentLinkageCode: string;
}

export interface ParentStudentLinkDto {
  linkId: number;
  parentUserId: number;
  studentUserId: number;
  studentFullName: string;
  linkedAt: string;
}

export interface LinkedStudentDto {
  studentUserId: number;
  fullName: string;
  email: string;
  hasActiveSubscription: boolean;
}

// ─── Pagination ──────────────────────────────────────────────────────────────

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPrevious: boolean;
  hasNext: boolean;
}

// ─── Admin filter params ─────────────────────────────────────────────────────

export interface SubscriptionFilter {
  pageNumber: number;
  pageSize: number;
  status?: SubscriptionStatus;
}