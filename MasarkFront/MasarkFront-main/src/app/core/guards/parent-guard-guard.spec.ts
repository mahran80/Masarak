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
import { parentGuard } from './parent-guard-guard';

describe('parentGuard', () => {
  const executeGuard: CanActivateFn = (...guardParameters) =>
    TestBed.runInInjectionContext(() => parentGuard(...guardParameters));

  const route = {} as ActivatedRouteSnapshot;
  const state = { url: '/protected-test' } as RouterStateSnapshot;

  let authMock: {
    isAuthenticated: ReturnType<typeof vi.fn>;
    isParent: ReturnType<typeof vi.fn>;
  };

  beforeEach(() => {
    authMock = {
      isAuthenticated: vi.fn(() => false),
      isParent: vi.fn(() => false),
    };

    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: AuthStateService, useValue: authMock },
      ],
    });
  });

  it('should be created and allow access when authenticated and parent', () => {
    expect(executeGuard).toBeTruthy();
    authMock.isAuthenticated.mockReturnValue(true);
    authMock.isParent.mockReturnValue(true);
    const router = TestBed.inject(Router);
    const createUrlTreeSpy = vi.spyOn(router, 'createUrlTree');

    const result = executeGuard(route, state);

    expect(result).toBe(true);
    expect(createUrlTreeSpy).not.toHaveBeenCalled();
  });

  it('should redirect authenticated non-parent to /dashboard', () => {
    authMock.isAuthenticated.mockReturnValue(true);
    authMock.isParent.mockReturnValue(false);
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

    // Case A: unauthenticated with isParent returning false
    authMock.isAuthenticated.mockReturnValue(false);
    authMock.isParent.mockReturnValue(false);

    const resultA = executeGuard(route, state);

    expect(resultA).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(resultA as UrlTree)).toBe('/auth/login');
    expect(createUrlTreeSpy).toHaveBeenCalledWith(['/auth/login']);
    expect(authMock.isParent).not.toHaveBeenCalled();

    // Case B: unauthenticated with isParent returning true
    createUrlTreeSpy.mockClear();
    authMock.isParent.mockClear();
    authMock.isAuthenticated.mockReturnValue(false);
    authMock.isParent.mockReturnValue(true);

    const resultB = executeGuard(route, state);

    expect(resultB).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(resultB as UrlTree)).toBe('/auth/login');
    expect(createUrlTreeSpy).toHaveBeenCalledWith(['/auth/login']);
    expect(authMock.isParent).not.toHaveBeenCalled();
  });

  it('should re-evaluate decision when role state changes', () => {
    const router = TestBed.inject(Router);
    authMock.isAuthenticated.mockReturnValue(true);
    authMock.isParent.mockReturnValue(true);

    const firstResult = executeGuard(route, state);
    expect(firstResult).toBe(true);

    authMock.isParent.mockReturnValue(false);

    const secondResult = executeGuard(route, state);
    expect(secondResult).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(secondResult as UrlTree)).toBe('/dashboard');
  });
});
