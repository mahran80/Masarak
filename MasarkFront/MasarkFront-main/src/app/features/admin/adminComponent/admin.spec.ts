import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';

import { AdminComponent } from './admin';
import { environment } from '../../../../environments/environment';

describe('Admin', () => {
  let component: AdminComponent;
  let fixture: ComponentFixture<AdminComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminComponent],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(AdminComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();

    const http = TestBed.inject(HttpTestingController);
    http.expectOne({
      method: 'GET',
      url: `${environment.apiUrl}/admin/dashboard`,
    }).flush({
      totalStudents: 0,
      activeTeachers: 0,
      totalRevenue: 0,
      recentActivities: [],
    });

    fixture.detectChanges();
    await fixture.whenStable();
  });

  afterEach(() => {
    TestBed.inject(HttpTestingController).verify();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should render the loaded admin dashboard', () => {
    const host = fixture.nativeElement as HTMLElement;

    expect(component.isLoading()).toBe(false);
    expect(host.querySelector('[dir="rtl"]')).not.toBeNull();
    expect(host.querySelector('h1')).not.toBeNull();
    expect(
      host.querySelector('a[href^="/dashboard/admin/users"]'),
    ).not.toBeNull();
  });
});
