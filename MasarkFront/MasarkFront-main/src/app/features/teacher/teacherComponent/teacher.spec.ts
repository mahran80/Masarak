import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';

import { TeacherComponent } from './teacher';
import { environment } from '../../../../environments/environment';

describe('Teacher', () => {
  let component: TeacherComponent;
  let fixture: ComponentFixture<TeacherComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TeacherComponent],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(TeacherComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();

    const http = TestBed.inject(HttpTestingController);

    http.expectOne({
      method: 'GET',
      url: `${environment.apiUrl}/teacher/dashboard/stats`,
    }).flush({
      totalStudents: 0,
      activeCourses: 0,
      assignmentsToGrade: 0,
      averagePerformance: 0,
    });

    http.expectOne({
      method: 'GET',
      url: `${environment.apiUrl}/teacher/dashboard/activities`,
    }).flush([]);

    http.expectOne(request =>
      request.method === 'GET' &&
      request.url === `${environment.apiUrl}/teacher/sessions` &&
      request.params.has('from') &&
      request.params.has('to'),
    ).flush([]);

    fixture.detectChanges();
    await fixture.whenStable();
  });

  afterEach(() => {
    TestBed.inject(HttpTestingController).verify();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should render the loaded teacher dashboard', () => {
    const host = fixture.nativeElement as HTMLElement;

    expect(component.isLoadingStats()).toBe(false);
    expect(component.isLoadingSessions()).toBe(false);
    expect(host.querySelector('.tc-page[dir="rtl"]')).not.toBeNull();
    expect(host.querySelector('h1.tc-greeting')).not.toBeNull();
    expect(host.querySelector('.tc-stats-grid')).not.toBeNull();
  });
});
