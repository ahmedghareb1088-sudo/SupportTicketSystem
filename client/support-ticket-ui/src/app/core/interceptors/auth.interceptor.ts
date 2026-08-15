import { inject } from '@angular/core';
import { PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { Router } from '@angular/router';

import {
  HttpErrorResponse,
  HttpInterceptorFn
} from '@angular/common/http';

import {
  BehaviorSubject,
  catchError,
  filter,
  finalize,
  switchMap,
  take,
  throwError
} from 'rxjs';

import { AuthService } from '../services/auth.service';

let isRefreshing = false;

const refreshTokenSubject = new BehaviorSubject<string | null>(null);

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const platformId = inject(PLATFORM_ID);
  const authService = inject(AuthService);
  const router = inject(Router);

  /*
   * During SSR there is no browser localStorage.
   */
  if (!isPlatformBrowser(platformId)) {
    return next(req);
  }

  /*
   * Authentication endpoints should not trigger
   * automatic refresh handling.
   */
  if (isAuthenticationRequest(req.url)) {
    return next(req);
  }

  const accessToken = authService.getAccessToken();

  /*
   * No access token means this is an unauthenticated request.
   */
  if (!accessToken) {
    return next(req);
  }

  const authenticatedRequest = addAccessToken(
    req,
    accessToken
  );

  return next(authenticatedRequest).pipe(

    catchError((error: HttpErrorResponse) => {

      if (error.status !== 401) {
        return throwError(() => error);
      }

      return handleUnauthorizedRequest(
        authenticatedRequest,
        next,
        authService,
        router
      );
    })

  );
};


function addAccessToken(
  req: Parameters<HttpInterceptorFn>[0],
  token: string
) {
  return req.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`
    }
  });
}


function handleUnauthorizedRequest(
  req: Parameters<HttpInterceptorFn>[0],
  next: Parameters<HttpInterceptorFn>[1],
  authService: AuthService,
  router: Router
) {

  /*
   * If another request is already refreshing the token,
   * wait for that refresh operation to complete.
   */
  if (isRefreshing) {

    return refreshTokenSubject.pipe(

      filter(token => token !== null),

      take(1),

      switchMap(token => {
        return next(
          addAccessToken(req, token!)
        );
      })

    );
  }

  isRefreshing = true;

  refreshTokenSubject.next(null);

  return authService.refreshToken().pipe(

    switchMap(response => {

      const newAccessToken = response.accessToken;

      refreshTokenSubject.next(newAccessToken);

      return next(
        addAccessToken(req, newAccessToken)
      );
    }),

    catchError(error => {

      authService.clearAuthentication();

      router.navigate(['/login']);

      return throwError(() => error);
    }),

    finalize(() => {
      isRefreshing = false;
    })

  );
}


function isAuthenticationRequest(url: string): boolean {

  return (
    url.endsWith('/auth/login') ||
    url.endsWith('/auth/refresh') ||
    url.endsWith('/auth/logout')
  );
}