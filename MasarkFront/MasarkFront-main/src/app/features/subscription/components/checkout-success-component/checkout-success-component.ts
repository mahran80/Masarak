import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { SubscriptionApiService } from '../../../../core/services/subscription-api-service';
import { AuthStateService } from '../../../../core/services/auth-state-service';
import { HybridVerifyResult } from '../../../../core/models/subscription.model';

@Component({
  selector: 'app-checkout-success',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './checkout-success-component.html',
})
export class CheckoutSuccessComponent implements OnInit {
  isVerifying = true;
  status: string | null = null;
  verificationResult: HybridVerifyResult | null = null;
  errorMessage: string | null = null;

  get verificationSuccess(): boolean {
    return this.status === 'Confirmed';
  }

  private subApi = inject(SubscriptionApiService);
  private auth = inject(AuthStateService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private cdr = inject(ChangeDetectorRef);

  ngOnInit() {
    this.route.queryParams.subscribe((params) => {
      const sessionId = params['session_id'];
      if (!sessionId) {
        this.isVerifying = false;
        this.status = 'Failed';
        this.errorMessage = 'لم يتم العثور على معرّف جلسة الدفع في الرابط.';
        this.cdr.detectChanges();
        return;
      }

      this.subApi.verifyCheckoutSession(sessionId).subscribe({
        next: (res) => {
          this.isVerifying = false;
          this.verificationResult = res;
          this.status = res.status; // 'Confirmed' | 'AdminReview' | 'PaidReview' | 'Failed'
          if (res.status === 'Failed') {
            this.errorMessage = res.message ?? 'انتهت صلاحية جلسة الدفع أو تعذر التحقق منها.';
          }
          this.cdr.detectChanges();
        },
        error: (err) => {
          this.isVerifying = false;
          this.status = 'Failed';
          this.errorMessage =
            err?.error?.message ?? 'حدث خطأ أثناء الاتصال بالخادم لتأكيد اشتراكك.';
          this.cdr.detectChanges();
        },
      });
    });
  }

  navigateToSchedule() {
    if (this.auth.userRole() === 'Student') {
      this.router.navigate(['/schedule']);
    } else {
      this.goBack();
    }
  }

  retrySubscription() {
    this.router.navigate(['/plans']);
  }

  goBack() {
    if (this.auth.userRole() === 'Parent') {
      this.router.navigate(['/dashboard/parent/subscriptions']);
    } else {
      this.router.navigate(['/my-subscription']);
    }
  }
}
