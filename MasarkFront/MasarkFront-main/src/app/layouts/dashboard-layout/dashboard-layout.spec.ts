import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';

import { DashboardLayoutComponent } from './dashboard-layout';
import { NotificationHubService } from '../../core/services/notification-hub.service';
import { environment } from '../../../environments/environment';

describe('DashboardLayout', () => {
  let component: DashboardLayoutComponent;
  let fixture: ComponentFixture<DashboardLayoutComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardLayoutComponent],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        {
          provide: NotificationHubService,
          useValue: {
            startConnection: () => undefined,
            stopConnection: () => undefined,
          },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(DashboardLayoutComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();

    const http = TestBed.inject(HttpTestingController);
    http.expectOne({
      method: 'GET',
      url: `${environment.apiUrl}/notifications?page=1&pageSize=50&unreadOnly=false`,
    }).flush({ items: [] });

    fixture.detectChanges();
    await fixture.whenStable();
  });

  afterEach(() => {
    TestBed.inject(HttpTestingController).verify();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should render the dashboard shell', () => {
    const host = fixture.nativeElement as HTMLElement;

    expect(host.querySelector('[dir="rtl"]')).not.toBeNull();
    expect(host.querySelector('header')).not.toBeNull();
    expect(host.querySelector('app-notification-bell')).not.toBeNull();
    expect(host.querySelector('router-outlet')).not.toBeNull();
  });
});
