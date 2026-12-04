import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';

import { CheckoutCancelComponent } from './checkout-cancel-component';

describe('CheckoutCancelComponent', () => {
  let component: CheckoutCancelComponent;
  let fixture: ComponentFixture<CheckoutCancelComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CheckoutCancelComponent],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(CheckoutCancelComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
    fixture.detectChanges();
    await fixture.whenStable();
  });

  afterEach(() => {
    TestBed.inject(HttpTestingController).verify();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should render the cancellation heading and navigation', () => {
    const host = fixture.nativeElement as HTMLElement;

    expect(host.querySelector('h1')?.textContent?.trim())
      .toBe('Checkout Cancelled');
    expect(host.querySelector('a[href="/plans"]')).not.toBeNull();
    expect(host.querySelector('a[href="/dashboard"]')).not.toBeNull();
  });
});
