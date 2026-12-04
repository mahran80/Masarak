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
import { authGuard } from './auth-guard-guard';

describe('authGuard', () => {
  const executeGuard: CanActivateFn = (...guardParameters) =>
    TestBed.runInInjectionContext(() => authGuard(...guardParameters));

  const route = {} as ActivatedRouteSnapshot;
  const state = { url: '/protected-test' } as RouterStateSnapshot;

  let authMock: {
    isAuthenticated: ReturnType<typeof vi.fn>;
  };

  beforeEach(() => {
    authMock = {
      isAuthenticated: vi.fn(() => false),
    };

    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: AuthStateService, useValue: authMock },
      ],
    });
  });

  it('should be created and allow access when authenticated', () => {
    expect(executeGuard).toBeTruthy();
    authMock.isAuthenticated.mockReturnValue(true);
    const router = TestBed.inject(Router);
    const createUrlTreeSpy = vi.spyOn(router, 'createUrlTree');

    const result = executeGuard(route, state);

    expect(result).toBe(true);
    expect(createUrlTreeSpy).not.toHaveBeenCalled();
  });

  it('should redirect unauthenticated users to /auth/login', () => {
    authMock.isAuthenticated.mockReturnValue(false);
    const router = TestBed.inject(Router);
    const createUrlTreeSpy = vi.spyOn(router, 'createUrlTree');

    const result = executeGuard(route, state);

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/auth/login');
    expect(createUrlTreeSpy).toHaveBeenCalledWith(['/auth/login']);
  });

  it('should re-evaluate decision when authentication state changes', () => {
    const router = TestBed.inject(Router);
    authMock.isAuthenticated.mockReturnValue(true);

    const firstResult = executeGuard(route, state);
    expect(firstResult).toBe(true);

    authMock.isAuthenticated.mockReturnValue(false);

    const secondResult = executeGuard(route, state);
    expect(secondResult).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(secondResult as UrlTree)).toBe('/auth/login');
  });
});
