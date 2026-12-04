import { TestBed } from '@angular/core/testing';
import {
  ActivatedRouteSnapshot,
  CanActivateFn,
  provideRouter,
  Router,
  RouterStateSnapshot,
  UrlTree,
} from '@angular/router';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { AuthStateService } from '../services/auth-state-service';
import { studentGuard } from './student-guard-guard';

describe('studentGuard', () => {
  const executeGuard: CanActivateFn = (...guardParameters) =>
    TestBed.runInInjectionContext(() => studentGuard(...guardParameters));

  const route = {} as ActivatedRouteSnapshot;
  const state = { url: '/protected-test' } as RouterStateSnapshot;

  let authMock: {
    isAuthenticated: ReturnType<typeof vi.fn>;
    isStudent: ReturnType<typeof vi.fn>;
  };

  beforeEach(() => {
    authMock = {
      isAuthenticated: vi.fn(() => false),
      isStudent: vi.fn(() => false),
    };

    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: AuthStateService, useValue: authMock },
      ],
    });
  });

  it('should be created and allow access when authenticated and student', () => {
    expect(executeGuard).toBeTruthy();
    authMock.isAuthenticated.mockReturnValue(true);
    authMock.isStudent.mockReturnValue(true);
    const router = TestBed.inject(Router);
    const createUrlTreeSpy = vi.spyOn(router, 'createUrlTree');

    const result = executeGuard(route, state);

    expect(result).toBe(true);
    expect(createUrlTreeSpy).not.toHaveBeenCalled();
  });

  it('should redirect authenticated non-student to /dashboard', () => {
    authMock.isAuthenticated.mockReturnValue(true);
    authMock.isStudent.mockReturnValue(false);
    const router = TestBed.inject(Router);
    const createUrlTreeSpy = vi.spyOn(router, 'createUrlTree');

    const result = executeGuard(route, state);

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/dashboard');
    expect(createUrlTreeSpy).toHaveBeenCalledWith(['/dashboard']);
  });

  it('should redirect unauthenticated users to /auth/login and short-circuit role check', () => {
    const router = TestBed.inject(Router);
    const createUrlTreeSpy = vi.spyOn(router, 'createUrlTree');

    // Case A: unauthenticated with isStudent returning false
    authMock.isAuthenticated.mockReturnValue(false);
    authMock.isStudent.mockReturnValue(false);

    const resultA = executeGuard(route, state);

    expect(resultA).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(resultA as UrlTree)).toBe('/auth/login');
    expect(createUrlTreeSpy).toHaveBeenCalledWith(['/auth/login']);
    expect(authMock.isStudent).not.toHaveBeenCalled();

    // Case B: unauthenticated with isStudent returning true
    createUrlTreeSpy.mockClear();
    authMock.isStudent.mockClear();
    authMock.isAuthenticated.mockReturnValue(false);
    authMock.isStudent.mockReturnValue(true);

    const resultB = executeGuard(route, state);

    expect(resultB).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(resultB as UrlTree)).toBe('/auth/login');
    expect(createUrlTreeSpy).toHaveBeenCalledWith(['/auth/login']);
    expect(authMock.isStudent).not.toHaveBeenCalled();
  });

  it('should re-evaluate decision when role state changes', () => {
    const router = TestBed.inject(Router);
    authMock.isAuthenticated.mockReturnValue(true);
    authMock.isStudent.mockReturnValue(true);

    const firstResult = executeGuard(route, state);
    expect(firstResult).toBe(true);

    authMock.isStudent.mockReturnValue(false);

    const secondResult = executeGuard(route, state);
    expect(secondResult).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(secondResult as UrlTree)).toBe('/dashboard');
  });
});
