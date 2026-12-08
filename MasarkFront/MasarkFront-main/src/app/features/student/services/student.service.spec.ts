import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { vi } from 'vitest';

import { environment } from '../../../../environments/environment';
import { AuthStateService } from '../../../core/services/auth-state-service';
import { SubscriptionApiService } from '../../../core/services/subscription-api-service';
import { StudentDashboardData } from '../models';
import { StudentService } from './student.service';

describe('StudentService (T_STU_UNIT_01)', () => {
  let service: StudentService;
  let httpTestingController: HttpTestingController;
  let subscriptionApiStub: { getMySubscriptionStatus: ReturnType<typeof vi.fn> };
  let authStateStub: {
    currentUser: ReturnType<typeof vi.fn>;
    user: ReturnType<typeof vi.fn>;
  };

  const baseUrl = `${environment.apiUrl}/student`;

  beforeEach(() => {
    subscriptionApiStub = {
      getMySubscriptionStatus: vi.fn(),
    };

    authStateStub = {
      currentUser: vi.fn().mockReturnValue({ fullName: 'Test Student' }),
      user: vi.fn().mockReturnValue({
        userId: 1,
        fullName: 'Test Student',
        email: 'student@example.com',
        isActive: true,
      }),
    };

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: SubscriptionApiService, useValue: subscriptionApiStub },
        { provide: AuthStateService, useValue: authStateStub },
      ],
    });

    service = TestBed.inject(StudentService);
    httpTestingController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  it('returns active_unplaced when subscription is active and my-class returns exact missing placement 404', () => {
    subscriptionApiStub.getMySubscriptionStatus.mockReturnValue(
      of({
        hasActiveSubscription: true,
        activeSubscription: { planType: 'monthly' },
      }),
    );

    let result: StudentDashboardData | undefined;
    service.getDashboardData().subscribe((data) => {
      result = data;
    });

    const req = httpTestingController.expectOne(`${baseUrl}/my-class`);
    expect(req.request.method).toBe('GET');
    req.flush(
      { message: 'Not enrolled in any class for this academic year.' },
      { status: 404, statusText: 'Not Found' },
    );

    expect(result).toBeDefined();
    expect(result?.placementState).toBe('active_unplaced');
    expect(result?.classInfo).toBeNull();
    expect(result?.courses).toEqual([]);
  });

  it('returns inactive_unplaced and makes no protected HTTP calls when subscription is inactive', () => {
    subscriptionApiStub.getMySubscriptionStatus.mockReturnValue(
      of({
        hasActiveSubscription: false,
        activeSubscription: null,
      }),
    );

    let result: StudentDashboardData | undefined;
    service.getDashboardData().subscribe((data) => {
      result = data;
    });

    httpTestingController.expectNone(`${baseUrl}/my-class`);
    httpTestingController.expectNone(`${baseUrl}/courses`);
    httpTestingController.expectNone(`${baseUrl}/schedule`);

    expect(result).toBeDefined();
    expect(result?.placementState).toBe('inactive_unplaced');
    expect(result?.classInfo).toBeNull();
  });

  it('returns inactive_unplaced when my-class returns flagged 402 SUBSCRIPTION_REQUIRED', () => {
    subscriptionApiStub.getMySubscriptionStatus.mockReturnValue(
      of({
        hasActiveSubscription: true,
        activeSubscription: { planType: 'monthly' },
      }),
    );

    let result: StudentDashboardData | undefined;
    service.getDashboardData().subscribe((data) => {
      result = data;
    });

    const req = httpTestingController.expectOne(`${baseUrl}/my-class`);
    expect(req.request.method).toBe('GET');
    req.flush(
      { code: 'SUBSCRIPTION_REQUIRED', message: 'Subscription required' },
      { status: 402, statusText: 'Payment Required' },
    );

    expect(result).toBeDefined();
    expect(result?.placementState).toBe('inactive_unplaced');
  });

  it('propagates unrelated 404 errors from my-class', () => {
    subscriptionApiStub.getMySubscriptionStatus.mockReturnValue(
      of({
        hasActiveSubscription: true,
        activeSubscription: { planType: 'monthly' },
      }),
    );

    let receivedError: unknown;
    service.getDashboardData().subscribe({
      error: (err) => {
        receivedError = err;
      },
    });

    const req = httpTestingController.expectOne(`${baseUrl}/my-class`);
    req.flush(
      { message: 'Some other resource not found' },
      { status: 404, statusText: 'Not Found' },
    );

    expect(receivedError).toBeTruthy();
    expect((receivedError as { status?: number }).status).toBe(404);
  });

  it('propagates 500 errors from my-class', () => {
    subscriptionApiStub.getMySubscriptionStatus.mockReturnValue(
      of({
        hasActiveSubscription: true,
        activeSubscription: { planType: 'monthly' },
      }),
    );

    let receivedError: unknown;
    service.getDashboardData().subscribe({
      error: (err) => {
        receivedError = err;
      },
    });

    const req = httpTestingController.expectOne(`${baseUrl}/my-class`);
    req.flush(
      { message: 'Internal server error' },
      { status: 500, statusText: 'Internal Server Error' },
    );

    expect(receivedError).toBeTruthy();
    expect((receivedError as { status?: number }).status).toBe(500);
  });

  it('re-queries prerequisites on refresh', () => {
    subscriptionApiStub.getMySubscriptionStatus
      .mockReturnValueOnce(
        of({
          hasActiveSubscription: false,
          activeSubscription: null,
        }),
      )
      .mockReturnValueOnce(
        of({
          hasActiveSubscription: true,
          activeSubscription: { planType: 'monthly' },
        }),
      );

    let firstResult: StudentDashboardData | undefined;
    service.getDashboardData().subscribe((data) => {
      firstResult = data;
    });
    expect(firstResult?.placementState).toBe('inactive_unplaced');

    let secondResult: StudentDashboardData | undefined;
    service.getDashboardData().subscribe((data) => {
      secondResult = data;
    });

    const req = httpTestingController.expectOne(`${baseUrl}/my-class`);
    req.flush(
      { message: 'Not enrolled in any class for this academic year.' },
      { status: 404, statusText: 'Not Found' },
    );

    expect(subscriptionApiStub.getMySubscriptionStatus).toHaveBeenCalledTimes(2);
    expect(secondResult?.placementState).toBe('active_unplaced');
  });
});
