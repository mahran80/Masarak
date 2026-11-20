import { Component, OnInit, OnDestroy, inject, HostListener, signal, computed, ViewChild, ElementRef } from '@angular/core';
import { Router, RouterOutlet, RouterLink, RouterLinkActive, NavigationEnd } from '@angular/router';
import { Subscription } from 'rxjs';
import { filter } from 'rxjs/operators';
import { AuthApiService } from '../../core/services/auth-api-service';
import { AuthStateService } from '../../core/services/auth-state-service';
import { NotificationBellComponent } from '../../shared/components/notification-bell/notification-bell.component';
import { NotificationService } from '../../core/services/notification.service';
import { NotificationHubService } from '../../core/services/notification-hub.service';
import { IconComponent } from '../../shared/components/icon/icon.component';

export interface NavItem {
  label: string;
  route: string;
  icon: string;
  exact?: boolean;
}

export interface BreadcrumbItem {
  label: string;
  url?: string;
}

@Component({
  selector: 'app-dashboard-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, NotificationBellComponent, IconComponent],
  templateUrl: './dashboard-layout.html',
  styleUrl: './dashboard-layout.css',
})
export class DashboardLayoutComponent implements OnInit, OnDestroy {
  private readonly authApi = inject(AuthApiService);
  private readonly authState = inject(AuthStateService);
  private readonly router = inject(Router);
  private readonly notificationService = inject(NotificationService);
  private readonly notificationHubService = inject(NotificationHubService);

  private routerSubscription?: Subscription;

  @ViewChild('mobileToggleBtn') mobileToggleBtn?: ElementRef<HTMLButtonElement>;

  private loadStoredUser(): any {
    try {
      const raw = localStorage.getItem('masarak_user');
      return raw ? JSON.parse(raw) : null;
    } catch {
      return null;
    }
  }

  private readonly initialUser = this.loadStoredUser();

  readonly userRole = computed(() => {
    return this.authState.userRole() || this.initialUser?.role || null;
  });

  readonly userName = computed(() => {
    return this.authState.user() || this.initialUser || null;
  });

  readonly userRoleDisplay = computed(() => {
    return this.authState.user() || this.initialUser || null;
  });

  readonly currentYear = new Date().getFullYear();

  // Responsive and layout state signals
  readonly isSidebarCollapsed = signal<boolean>(false);
  readonly isMobileDrawerOpen = signal<boolean>(false);
  readonly isUserMenuOpen = signal<boolean>(false);
  readonly isMobileView = signal<boolean>(
    typeof window !== 'undefined' ? window.innerWidth < 768 : false
  );
  readonly breadcrumbs = signal<BreadcrumbItem[]>(
    this.computeBreadcrumbs(typeof window !== 'undefined' ? window.location.pathname : '')
  );

  @HostListener('window:resize')
  onResize(): void {
    if (typeof window !== 'undefined') {
      const mobile = window.innerWidth < 768;
      this.isMobileView.set(mobile);
      if (!mobile && this.isMobileDrawerOpen()) {
        this.isMobileDrawerOpen.set(false);
      }
    }
  }

  // Synchronous route matching predicate to ensure immediate active highlighting during initial render
  isItemActive(route: string, exact?: boolean): boolean {
    const rawUrl = typeof window !== 'undefined' && window.location.pathname ? window.location.pathname : this.router.url;
    const currentUrl = (rawUrl || '').split('?')[0].split('#')[0].replace(/\/+$/, '');
    const target = (route || '').split('?')[0].split('#')[0].replace(/\/+$/, '');
    if (exact) {
      return currentUrl === target;
    }
    return currentUrl === target || currentUrl.startsWith(target + '/');
  }

  // Default vector avatar fallback
  readonly userAvatar = "data:image/svg+xml;charset=UTF-8,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' fill='%2394a3b8'%3E%3Cpath d='M12 12c2.21 0 4-1.79 4-4s-1.79-4-4-4-4 1.79-4 4 1.79 4 4 4zm0 2c-2.67 0-8 1.34-8 4v2h16v-2c0-2.66-5.33-4-8-4z'/%3E%3C/svg%3E";

  // Arabic role badge display for sidebar header
  readonly roleBadgeText = computed(() => {
    const role = this.userRole();
    switch (role) {
      case 'Admin': return 'مدير';
      case 'Teacher': return 'معلم';
      case 'Student': return 'طالب';
      case 'Parent': return 'ولي أمر';
      default: return '';
    }
  });

  // Admin Navigation Items (12 destinations)
  readonly adminNavItems: NavItem[] = [
    { label: 'نظرة عامة للمدير', route: '/dashboard/admin', icon: 'chart', exact: true },
    { label: 'إدارة المستخدمين', route: '/dashboard/admin/users', icon: 'users' },
    { label: 'دليل المعلمين', route: '/dashboard/admin/teachers', icon: 'user' },
    { label: 'الإدارة الأكاديمية', route: '/dashboard/admin/academic', icon: 'building' },
    { label: 'جدول الحصص', route: '/dashboard/admin/schedule', icon: 'calendar' },
    { label: 'تقارير الأداء', route: '/dashboard/admin/performance', icon: 'trend-up' },
    { label: 'إدارة المحتوى', route: '/dashboard/admin/content-moderation', icon: 'shield' },
    { label: 'إدارة الاشتراكات', route: '/dashboard/admin/subscriptions', icon: 'credit-card' },
    { label: 'إدارة الخطط', route: '/dashboard/admin/plans', icon: 'clipboard-document-list' },
    { label: 'تحليلات المنصة', route: '/dashboard/admin/platform-analytics', icon: 'chart' },
    { label: 'قوالب الذكاء الاصطناعي', route: '/dashboard/admin/prompt-editor', icon: 'robot' },
    { label: 'المحادثات', route: '/dashboard/chat', icon: 'chat' },
  ];

  // Teacher Navigation Items (11 destinations)
  readonly teacherNavItems: NavItem[] = [
    { label: 'لوحة المعلم', route: '/dashboard/teacher', icon: 'chart', exact: true },
    { label: 'المقررات الدراسية', route: '/dashboard/teacher/courses', icon: 'book-open' },
    { label: 'الدروس', route: '/dashboard/teacher/lessons', icon: 'academic-cap' },
    { label: 'الطلاب', route: '/dashboard/teacher/students', icon: 'users' },
    { label: 'الحصص المباشرة', route: '/dashboard/teacher/sessions', icon: 'video' },
    { label: 'إنشاء واجب', route: '/dashboard/teacher/assessment/assignments/create', icon: 'clipboard-document-list' },
    { label: 'الاختبارات', route: '/dashboard/teacher/exams', icon: 'document-check' },
    { label: 'إنشاء اختبار', route: '/dashboard/teacher/assessment/exams/create', icon: 'pencil-square' },
    { label: 'لوحة التصحيح', route: '/dashboard/teacher/assessment/grading', icon: 'check-badge' },
    { label: 'بنك الأسئلة', route: '/dashboard/teacher/assessment/question-bank', icon: 'folder-open' },
    { label: 'المحادثات', route: '/dashboard/chat', icon: 'chat' },
  ];

  // Student Navigation Items (11 destinations)
  readonly studentNavItems: NavItem[] = [
    { label: 'لوحة تحكم الطالب', route: '/dashboard/student', icon: 'chart', exact: true },
    { label: 'دروسي', route: '/dashboard/student/courses', icon: 'book' },
    { label: 'الدروس والوحدات', route: '/dashboard/student/lessons', icon: 'book-open' },
    { label: 'مكتبة المحتوى والدروس', route: '/dashboard/student/content', icon: 'archive' },
    { label: 'الواجبات', route: '/dashboard/student/assignments', icon: 'clipboard-document-list' },
    { label: 'الاختبارات', route: '/dashboard/student/exams', icon: 'document-check' },
    { label: 'الدرجات', route: '/dashboard/student/grades', icon: 'check-badge' },
    { label: 'الجدول الأسبوعي', route: '/dashboard/student/schedule', icon: 'calendar' },
    { label: 'رؤى التعلم', route: '/dashboard/student/insights', icon: 'trend-up' },
    { label: 'الخطط والاشتراكات', route: '/plans', icon: 'credit-card' },
    { label: 'المحادثات', route: '/dashboard/chat', icon: 'chat' },
  ];

  // Parent Navigation Items (5 destinations)
  readonly parentNavItems: NavItem[] = [
    { label: 'الرئيسية', route: '/dashboard/parent', icon: 'home', exact: true },
    { label: 'أبنائي', route: '/dashboard/parent/children', icon: 'family' },
    { label: 'إضافة طالب جديد', route: '/dashboard/parent/onboarding/add-student', icon: 'plus' },
    { label: 'الخطط والاشتراكات', route: '/dashboard/parent/subscriptions', icon: 'credit-card' },
    { label: 'المحادثات', route: '/dashboard/chat', icon: 'chat' },
  ];

  // Dynamically select navigation items according to active user role
  readonly currentNavItems = computed<NavItem[]>(() => {
    const role = this.userRole();
    switch (role) {
      case 'Admin': return this.adminNavItems;
      case 'Teacher': return this.teacherNavItems;
      case 'Student': return this.studentNavItems;
      case 'Parent': return this.parentNavItems;
      default: return [];
    }
  });

  @HostListener('document:keydown.escape')
  onEscapeKey(): void {
    if (this.isMobileDrawerOpen()) {
      this.isMobileDrawerOpen.set(false);
      this.mobileToggleBtn?.nativeElement?.focus();
    }
    this.closeMenus();
  }

  toggleSidebar(): void {
    this.isSidebarCollapsed.update(v => !v);
  }

  toggleMobileDrawer(): void {
    this.isMobileDrawerOpen.update(v => !v);
  }

  closeMobileDrawer(): void {
    this.isMobileDrawerOpen.set(false);
    this.mobileToggleBtn?.nativeElement?.focus();
  }

  onNavLinkClick(): void {
    if (this.isMobileDrawerOpen()) {
      this.isMobileDrawerOpen.set(false);
      this.mobileToggleBtn?.nativeElement?.focus();
    }
  }

  toggleUserMenu(event?: Event): void {
    if (event) {
      event.stopPropagation();
    }
    this.isUserMenuOpen.update(v => !v);
  }

  closeMenus(): void {
    this.isUserMenuOpen.set(false);
  }

  ngOnInit(): void {
    // Only connect real-time services for active authenticated sessions, skip dummy audit tokens
    const token = localStorage.getItem('masarak_access_token');
    const isAudit = !token || token.startsWith('audit-');

    if (!isAudit) {
      try {
        this.notificationService.loadNotifications();
        this.notificationHubService.startConnection();
      } catch (_) {}
    }

    // Initialize breadcrumbs for current URL
    const initialPath = (typeof window !== 'undefined' && window.location.pathname) ? window.location.pathname : this.router.url;
    this.updateBreadcrumbs(initialPath);

    // Track route changes for dynamic breadcrumb computation
    this.routerSubscription = this.router.events
      .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
      .subscribe((event: NavigationEnd) => {
        this.updateBreadcrumbs(event.urlAfterRedirects || event.url);
      });
  }

  ngOnDestroy(): void {
    try {
      this.notificationHubService.stopConnection();
    } catch (_) {}
    this.routerSubscription?.unsubscribe();
  }

  onAvatarError(event: any): void {
    event.target.src = this.userAvatar;
  }

  logout(): void {
    try {
      this.notificationHubService.stopConnection();
    } catch (_) {}

    const refreshToken = localStorage.getItem('masarak_refresh_token');

    // Cleanly clear reactive signals and persistent storage via AuthStateService
    this.authState.clearAuth();

    if (refreshToken && !refreshToken.startsWith('audit-')) {
      this.authApi.logout(refreshToken).subscribe({
        next: () => this.router.navigate(['/auth/login']),
        error: () => this.router.navigate(['/auth/login']),
      });
      return;
    }

    this.router.navigate(['/auth/login']);
  }

  private updateBreadcrumbs(url: string): void {
    this.breadcrumbs.set(this.computeBreadcrumbs(url));
  }

  private computeBreadcrumbs(url: string): BreadcrumbItem[] {
    const cleanUrl = (url || '').split('?')[0].split('#')[0].replace(/\/+$/, '');
    const items: BreadcrumbItem[] = [
      { label: 'الرئيسية', url: '/' }
    ];

    if (cleanUrl.startsWith('/dashboard/admin')) {
      if (cleanUrl === '/dashboard/admin') {
        items.push({ label: 'لوحة المدير' });
      } else {
        items.push({ label: 'لوحة المدير', url: '/dashboard/admin' });
        const sub = cleanUrl.substring('/dashboard/admin/'.length);
        const map: Record<string, string> = {
          'users': 'إدارة المستخدمين',
          'teachers': 'دليل المعلمين',
          'academic': 'الإدارة الأكاديمية',
          'schedule': 'جدول الحصص',
          'performance': 'تقارير الأداء',
          'content-moderation': 'إدارة المحتوى',
          'subscriptions': 'إدارة الاشتراكات',
          'plans': 'إدارة الخطط',
          'platform-analytics': 'تحليلات المنصة',
          'prompt-editor': 'قوالب الذكاء الاصطناعي',
        };
        if (map[sub]) {
          items.push({ label: map[sub] });
        } else if (sub.startsWith('heatmap/')) {
          items.push({ label: 'خريطة التفاعل' });
        } else {
          items.push({ label: sub });
        }
      }
    } else if (cleanUrl.startsWith('/dashboard/teacher')) {
      if (cleanUrl === '/dashboard/teacher') {
        items.push({ label: 'لوحة المعلم' });
      } else {
        items.push({ label: 'لوحة المعلم', url: '/dashboard/teacher' });
        const sub = cleanUrl.substring('/dashboard/teacher/'.length);
        const map: Record<string, string> = {
          'courses': 'المقررات الدراسية',
          'lessons': 'الدروس',
          'students': 'الطلاب',
          'sessions': 'الحصص المباشرة',
          'assessment/assignments/create': 'إنشاء واجب',
          'exams': 'الاختبارات',
          'assessment/exams/create': 'إنشاء اختبار',
          'assessment/grading': 'لوحة التصحيح',
          'assessment/question-bank': 'بنك الأسئلة',
        };
        if (map[sub]) {
          items.push({ label: map[sub] });
        } else if (sub.startsWith('assessment/assignments/') && sub.endsWith('/submissions')) {
          items.push({ label: 'تسليمات الواجب' });
        } else if (sub.startsWith('assessment/grading/exam/')) {
          items.push({ label: 'تصحيح الاختبار' });
        } else if (sub.startsWith('sessions/') && sub.endsWith('/live')) {
          items.push({ label: 'الغرفة المباشرة' });
        } else if (sub.startsWith('sessions/') && sub.endsWith('/attendance')) {
          items.push({ label: 'حضور الحصة' });
        } else if (sub.startsWith('analytics/')) {
          items.push({ label: 'تحليل الأداء' });
        } else if (sub.startsWith('parent-report/')) {
          items.push({ label: 'تقرير ولي الأمر' });
        } else if (sub.startsWith('class-analytics/')) {
          items.push({ label: 'تحليلات الفصل' });
        } else if (sub.startsWith('student-insight/')) {
          items.push({ label: 'رؤى الطالب' });
        } else {
          items.push({ label: sub });
        }
      }
    } else if (cleanUrl.startsWith('/dashboard/student')) {
      if (cleanUrl === '/dashboard/student') {
        items.push({ label: 'لوحة الطالب' });
      } else {
        items.push({ label: 'لوحة الطالب', url: '/dashboard/student' });
        const sub = cleanUrl.substring('/dashboard/student/'.length);
        const map: Record<string, string> = {
          'courses': 'المقررات الدراسية',
          'lessons': 'الدروس والوحدات',
          'content': 'مكتبة المحتوى والدروس',
          'library': 'مكتبة الدروس',
          'assignments': 'الواجبات',
          'exams': 'الاختبارات',
          'grades': 'الدرجات',
          'schedule': 'الجدول الأسبوعي',
          'insights': 'رؤى التعلم',
        };
        if (map[sub]) {
          items.push({ label: map[sub] });
        } else if (sub.startsWith('exams/result/')) {
          items.push({ label: 'نتيجة الاختبار' });
        } else {
          items.push({ label: map[sub] || sub });
        }
      }
    } else if (cleanUrl.startsWith('/dashboard/parent')) {
      if (cleanUrl === '/dashboard/parent') {
        items.push({ label: 'لوحة ولي الأمر' });
      } else {
        items.push({ label: 'لوحة ولي الأمر', url: '/dashboard/parent' });
        const sub = cleanUrl.substring('/dashboard/parent/'.length);
        const map: Record<string, string> = {
          'children': 'أبنائي',
          'onboarding/add-student': 'إضافة طالب جديد',
          'subscriptions': 'الخطط والاشتراكات',
          'profile': 'الملف الشخصي',
          'link': 'ربط حساب طالب',
        };
        if (map[sub]) {
          items.push({ label: map[sub] });
        } else if (sub.startsWith('reports/')) {
          items.push({ label: 'تقارير الطالب الذكية' });
        } else if (sub.startsWith('attendance/')) {
          items.push({ label: 'سجل حضور الطالب' });
        } else if (sub.startsWith('alerts/')) {
          items.push({ label: 'تنبيهات الطالب' });
        } else if (sub.startsWith('schedule/')) {
          items.push({ label: 'جدول الطالب الأسبوعي' });
        } else if (sub.startsWith('child-profile/')) {
          items.push({ label: 'الملف التعريفي للطالب' });
        } else {
          items.push({ label: sub });
        }
      }
    } else if (cleanUrl === '/dashboard/chat') {
      items.push({ label: 'المحادثات' });
    } else if (cleanUrl === '/dashboard/profile') {
      items.push({ label: 'حسابي' });
    } else if (cleanUrl === '/dashboard/change-password') {
      items.push({ label: 'تغيير كلمة المرور' });
    } else if (cleanUrl === '/plans') {
      items.push({ label: 'الخطط والاشتراكات' });
    }

    return items;
  }
}
