import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';

import { ResetPasswordComponent } from './reset-password-component';

describe('ResetPasswordComponent', () => {
  let component: ResetPasswordComponent;
  let fixture: ComponentFixture<ResetPasswordComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ResetPasswordComponent],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(ResetPasswordComponent);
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

  it('should render the reset-password form', () => {
    const host = fixture.nativeElement as HTMLElement;

    expect(host.querySelector('form')).not.toBeNull();
    expect(host.querySelector('input[formControlName="token"]'))
      .not.toBeNull();
    expect(host.querySelector('input[formControlName="newPassword"]'))
      .not.toBeNull();
    expect(
      host.querySelector('input[formControlName="confirmNewPassword"]'),
    ).not.toBeNull();
    expect(host.querySelector('button[type="submit"]')).not.toBeNull();
  });
});
