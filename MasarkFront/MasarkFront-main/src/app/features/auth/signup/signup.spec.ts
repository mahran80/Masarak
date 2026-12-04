import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';

import { Signup } from './signup';

describe('Signup', () => {
  let component: Signup;
  let fixture: ComponentFixture<Signup>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Signup],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(Signup);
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

  it('should render the parent signup form', () => {
    const host = fixture.nativeElement as HTMLElement;

    expect(component.mode).toBe('Parent');
    expect(host.querySelector('form')).not.toBeNull();
    expect(host.querySelector('input[formControlName="fullName"]'))
      .not.toBeNull();
    expect(host.querySelector('input[formControlName="email"]'))
      .not.toBeNull();
    expect(host.querySelector('input[formControlName="password"]'))
      .not.toBeNull();
    expect(host.querySelector('button[type="submit"]')).not.toBeNull();
  });
});
