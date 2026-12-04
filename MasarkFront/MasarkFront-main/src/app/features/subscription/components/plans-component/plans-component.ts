import { Component, inject, signal, OnInit, Input, Output, EventEmitter, DestroyRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Subject, of } from 'rxjs';
import { switchMap, catchError } from 'rxjs/operators';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { IconComponent } from '../../../../shared/components/icon/icon.component';
import { SubscriptionApiService } from '../../../../core/services/subscription-api-service';
import { AuthStateService } from '../../../../core/services/auth-state-service';
import {
  PlanDto,
  CheckoutSubjectOptionDto,
  SectionOptionDto,
  InitiateCheckoutRequest
} from '../../../../core/models/subscription.model';
import { ClassSchedulePickerComponent } from '../class-schedule-picker/class-schedule-picker.component';
import { environment } from '../../../../../environments/environment';

@Component({
  selector: 'plans-component',
  standalone: true,
  imports: [IconComponent, CommonModule, ClassSchedulePickerComponent],
  templateUrl: './plans-component.html',
})
export class PlansComponent implements OnInit {
  private subApi = inject(SubscriptionApiService);
  private destroyRef = inject(DestroyRef);
  readonly auth = inject(AuthStateService);
  private router = inject(Router);

  @Input() handleCheckout = true;
  @Input() disabledPlanId: number | null = null; // To disable the currently active plan
  @Input() isProcessingPlanId: number | null = null; // For external loading state
  @Input() childStudentId: number | null = null; // When parent is purchasing for a child

  @Output() planSelected = new EventEmitter<PlanDto>();

  plans = signal<PlanDto[]>([]);
  loading = signal(true);
  error = signal<string | null>(null);
  checkingOutPlanId = signal<number | null>(null);
  checkoutError = signal<string | null>(null);

  // ENR-01 Hybrid Selection State
  selectedPlan = signal<PlanDto | null>(null);
  availableSubjects = signal<CheckoutSubjectOptionDto[]>([]);
  selectedSubjectIds = signal<number[]>([]);
  eligibleSections = signal<SectionOptionDto[]>([]);
  selectedClassId = signal<number | null>(null);
  loadingOptions = signal<boolean>(false);
  maxAllowedSubjects = signal<number>(1);

  private readonly optionsQuery$ = new Subject<{
    planId: number;
    childStudentId?: number;
    subjectIds: number[];
  }>();

  ngOnInit(): void {
    this.optionsQuery$
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        switchMap((q) => {
          this.loadingOptions.set(true);
          return this.subApi.getCheckoutOptions(q.planId, q.childStudentId, q.subjectIds).pipe(
            catchError(() => of(null))
          );
        })
      )
      .subscribe((res) => {
        this.loadingOptions.set(false);
        if (res) {
          this.availableSubjects.set(res.subjects || []);
          const sections = res.sections || [];
          this.eligibleSections.set(sections);

          const currentSelected = this.selectedClassId();
          if (currentSelected && !sections.some((s) => s.classId === currentSelected)) {
            // Selected class is no longer valid with current subject selection
            this.selectedClassId.set(
              res.defaultClassId && sections.some((s) => s.classId === res.defaultClassId)
                ? res.defaultClassId
                : null
            );
          } else if (!currentSelected && res.defaultClassId) {
            this.selectedClassId.set(res.defaultClassId);
          }
        }
      });

    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.subApi.getPlans().subscribe({
      next: (plans) => {
        this.plans.set(plans);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err?.error?.message ?? 'Failed to load plans.');
        this.loading.set(false);
      },
    });
  }

  onSelectPlan(plan: PlanDto): void {
    if (this.disabledPlanId === plan.planId) return;

    if (!this.handleCheckout) {
      this.planSelected.emit(plan);
      return;
    }

    if (!this.auth.isAuthenticated()) {
      this.router.navigate(['/my-subscription']);
      return;
    }

    // If PerSubject plan, open the subject and class schedule picker
    if (plan.type === 'PerSubject') {
      this.selectedPlan.set(plan);
      this.maxAllowedSubjects.set(plan.maxSubjects || 1);
      this.selectedSubjectIds.set([]);
      this.selectedClassId.set(null);
      this.eligibleSections.set([]);
      this.loadCheckoutOptions(plan.planId);
      return;
    }

    // Standard FullCurriculum / Monthly checkout
    this.checkingOutPlanId.set(plan.planId);
    this.checkoutError.set(null);

    this.subApi.initiateCheckout(plan.planId).subscribe({
      next: (result) => {
        this.checkingOutPlanId.set(null);
        window.location.href = result.checkoutUrl;
      },
      error: (err) => {
        this.checkingOutPlanId.set(null);
        this.checkoutError.set(
          err?.error?.message ?? 'Could not start checkout. Please try again.',
        );
      },
    });
  }

  loadCheckoutOptions(planId: number): void {
    this.optionsQuery$.next({
      planId,
      childStudentId: this.childStudentId ?? undefined,
      subjectIds: this.selectedSubjectIds(),
    });
  }

  toggleSubject(subjectId: number): void {
    const current = [...this.selectedSubjectIds()];
    const index = current.indexOf(subjectId);
    if (index > -1) {
      current.splice(index, 1);
    } else {
      if (current.length >= this.maxAllowedSubjects()) {
        return; // Exceeded limit
      }
      current.push(subjectId);
    }
    this.selectedSubjectIds.set(current);

    // Refresh eligible sections
    const plan = this.selectedPlan();
    if (plan) {
      this.loadCheckoutOptions(plan.planId);
    }
  }

  onClassSelected(classId: number): void {
    this.selectedClassId.set(classId);
  }

  closeSubjectPicker(): void {
    this.selectedPlan.set(null);
    this.selectedSubjectIds.set([]);
    this.eligibleSections.set([]);
    this.selectedClassId.set(null);
    this.checkoutError.set(null);
  }

  proceedWithHybridCheckout(): void {
    const plan = this.selectedPlan();
    if (!plan) return;
    if (this.selectedSubjectIds().length === 0) {
      this.checkoutError.set('يرجى اختيار مادة دراسية واحدة على الأقل للمتابعة.');
      return;
    }

    this.checkingOutPlanId.set(plan.planId);
    this.checkoutError.set(null);

    const body: InitiateCheckoutRequest = {
      planId: plan.planId,
      successUrl: environment.stripeSuccessUrl,
      cancelUrl: environment.stripeCancelUrl,
      subjectIds: this.selectedSubjectIds(),
      childStudentId: this.childStudentId ?? undefined,
      preferredClassId: this.selectedClassId() ?? undefined,
    };

    this.subApi.initiateCheckout(body).subscribe({
      next: (result) => {
        this.checkingOutPlanId.set(null);
        if (result.checkoutUrl) {
          window.location.href = result.checkoutUrl;
        } else if (result.requestId) {
          // AdminReview case
          this.router.navigate(['/my-subscription'], { queryParams: { reviewId: result.requestId } });
        }
      },
      error: (err) => {
        this.checkingOutPlanId.set(null);
        this.checkoutError.set(
          err?.error?.message ?? 'تعذر بدء عملية الدفع أو التسكين. يرجى المحاولة مرة أخرى.',
        );
      },
    });
  }
}
