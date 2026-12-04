import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  PlanDto,
  SubscriptionDto,
  SubscriptionStatusResponse,
  InitiateCheckoutRequest,
  CheckoutResult,
  AdminActivateRequest,
  PagedResult,
  SubscriptionFilter,
  CheckoutOptionsDto,
  HybridEnrollmentState,
  HybridEnrollmentAdminDto,
  ResolveHybridEnrollmentRequest,
  HybridVerifyResult,
} from '../models/subscription.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class SubscriptionApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/subscriptions`;
  private readonly planBase = `${environment.apiUrl}/plans`;

  // ── Plans (public) ──────────────────────────────────────────────────────────
  getPlans(): Observable<PlanDto[]> {
    return this.http.get<PlanDto[]>(this.planBase);
  }

  // ── Checkout & Hybrid Options (ENR-01) ──────────────────────────────────────
  getCheckoutOptions(
    planId: number,
    childStudentId?: number,
    subjectIds?: number[],
    weekStart?: string
  ): Observable<CheckoutOptionsDto> {
    let params = new HttpParams().set('planId', planId.toString());
    if (childStudentId) {
      params = params.set('childStudentId', childStudentId.toString());
    }
    if (subjectIds && subjectIds.length > 0) {
      subjectIds.forEach((id) => {
        params = params.append('subjectIds', id.toString());
      });
    }
    if (weekStart) {
      params = params.set('weekStart', weekStart);
    }
    const token = localStorage.getItem('masarak_access_token');
    const headers = token
      ? new HttpHeaders({ Authorization: `Bearer ${token}` })
      : new HttpHeaders();

    return this.http.get<CheckoutOptionsDto>(`${this.base}/checkout/options`, { params, headers });
  }

  initiateCheckout(requestOrPlanId: number | InitiateCheckoutRequest): Observable<CheckoutResult> {
    const body: InitiateCheckoutRequest =
      typeof requestOrPlanId === 'number'
        ? {
            planId: requestOrPlanId,
            successUrl: environment.stripeSuccessUrl,
            cancelUrl: environment.stripeCancelUrl,
          }
        : {
            ...requestOrPlanId,
            successUrl: requestOrPlanId.successUrl || environment.stripeSuccessUrl,
            cancelUrl: requestOrPlanId.cancelUrl || environment.stripeCancelUrl,
          };

    const token = localStorage.getItem('masarak_access_token');
    const headers = token
      ? new HttpHeaders({ Authorization: `Bearer ${token}` })
      : new HttpHeaders();

    return this.http.post<CheckoutResult>(`${this.base}/checkout`, body, { headers });
  }

  verifyCheckoutSession(sessionId: string): Observable<HybridVerifyResult> {
    const token = localStorage.getItem('masarak_access_token');
    const headers = token
      ? new HttpHeaders({ Authorization: `Bearer ${token}` })
      : new HttpHeaders();

    return this.http.post<HybridVerifyResult>(
      `${this.base}/checkout/verify?sessionId=${encodeURIComponent(sessionId)}`,
      { sessionId },
      { headers }
    );
  }

  // ── User subscription ───────────────────────────────────────────────────────
  /** GET /api/subscriptions/me */
  getMySubscriptionStatus(): Observable<SubscriptionStatusResponse> {
    return this.http.get<SubscriptionStatusResponse>(`${this.base}/me`);
  }

  /** GET /api/subscriptions/me/history */
  getMyHistory(): Observable<SubscriptionDto[]> {
    return this.http.get<SubscriptionDto[]>(`${this.base}/me/history`);
  }

  // ── Admin ───────────────────────────────────────────────────────────────────
  /** GET /api/admin/subscriptions?page=&pageSize=&status= */
  getAllSubscriptions(filter: SubscriptionFilter): Observable<PagedResult<SubscriptionDto>> {
    let params = new HttpParams()
      .set('page', filter.pageNumber.toString())
      .set('pageSize', filter.pageSize.toString());
    if (filter.status) params = params.set('status', filter.status);
    return this.http.get<PagedResult<SubscriptionDto>>(
      `${environment.apiUrl}/admin/subscriptions`,
      { params },
    );
  }

  /** POST /api/subscriptions/admin/activate */
  adminActivate(req: AdminActivateRequest): Observable<SubscriptionDto> {
    return this.http.post<SubscriptionDto>(`${this.base}/admin/activate`, req);
  }

  /** POST /api/subscriptions/admin/cancel/{id} */
  adminCancel(subscriptionId: number, reason: string): Observable<void> {
    return this.http.post<void>(`${this.base}/admin/cancel/${subscriptionId}`, { reason });
  }

  /** GET /api/admin/hybrid-enrollments */
  getHybridEnrollments(
    gradeId?: number,
    academicYear?: number,
    status?: HybridEnrollmentState,
    page: number = 1,
    pageSize: number = 20
  ): Observable<PagedResult<HybridEnrollmentAdminDto>> {
    let params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());
    if (gradeId != null) params = params.set('gradeId', gradeId.toString());
    if (academicYear != null) params = params.set('academicYear', academicYear.toString());
    if (status) params = params.set('status', status);

    return this.http.get<PagedResult<HybridEnrollmentAdminDto>>(
      `${environment.apiUrl}/admin/hybrid-enrollments`,
      { params }
    );
  }

  /** POST /api/admin/hybrid-enrollments/resolve */
  resolveHybridEnrollment(
    request: ResolveHybridEnrollmentRequest
  ): Observable<HybridEnrollmentAdminDto> {
    return this.http.post<HybridEnrollmentAdminDto>(
      `${environment.apiUrl}/admin/hybrid-enrollments/resolve`,
      request
    );
  }
}
