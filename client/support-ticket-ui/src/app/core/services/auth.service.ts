import { Injectable, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { PLATFORM_ID } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of, tap } from 'rxjs';

import { environment } from '../../../environments/environment';

import { LoginRequest } from '../models/auth/login-request.model';
import { LoginResponse } from '../models/auth/login-response.model';
import { RefreshTokenRequest } from '../models/auth/refresh-token-request.model';
import { LogoutRequest } from '../models/auth/logout-request.model';
import { User } from '../models/auth/user.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly platformId = inject(PLATFORM_ID);

  private readonly apiUrl = `${environment.apiUrl}/auth`;

  private readonly accessTokenKey = 'access_token';
  private readonly refreshTokenKey = 'refresh_token';
  private readonly currentUserKey = 'current_user';

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(
        `${this.apiUrl}/login`,
        request
      )
      .pipe(
        tap(response => {
          this.storeAuthentication(response);
        })
      );
  }

  refreshToken(): Observable<LoginResponse> {
    const refreshToken = this.getRefreshToken();

    if (!refreshToken) {
      throw new Error('Refresh token is not available.');
    }

    const request: RefreshTokenRequest = {
      refreshToken
    };

    return this.http
      .post<LoginResponse>(
        `${this.apiUrl}/refresh`,
        request
      )
      .pipe(
        tap(response => {
          this.storeAuthentication(response);
        })
      );
  }

  logout(): Observable<void> {
    const refreshToken = this.getRefreshToken();

    if (!refreshToken) {
      this.clearAuthentication();

      return of(void 0);
    }

    const request: LogoutRequest = {
      refreshToken
    };

    return this.http
      .post<void>(
        `${this.apiUrl}/logout`,
        request
      )
      .pipe(
        tap(() => {
          this.clearAuthentication();
        })
      );
  }

  isAuthenticated(): boolean {
    return !!this.getAccessToken();
  }

  getAccessToken(): string | null {
    if (!isPlatformBrowser(this.platformId)) {
      return null;
    }

    return localStorage.getItem(this.accessTokenKey);
  }

  getRefreshToken(): string | null {
    if (!isPlatformBrowser(this.platformId)) {
      return null;
    }

    return localStorage.getItem(this.refreshTokenKey);
  }

  getCurrentUser(): User | null {
    if (!isPlatformBrowser(this.platformId)) {
      return null;
    }

    const userJson = localStorage.getItem(this.currentUserKey);

    if (!userJson) {
      return null;
    }

    try {
      return JSON.parse(userJson) as User;
    } catch {
      this.clearAuthentication();
      return null;
    }
  }

  clearAuthentication(): void {
    if (!isPlatformBrowser(this.platformId)) {
      return;
    }

    localStorage.removeItem(this.accessTokenKey);
    localStorage.removeItem(this.refreshTokenKey);
    localStorage.removeItem(this.currentUserKey);
  }

  private storeAuthentication(response: LoginResponse): void {
    if (!isPlatformBrowser(this.platformId)) {
      return;
    }

    localStorage.setItem(
      this.accessTokenKey,
      response.accessToken
    );

    localStorage.setItem(
      this.refreshTokenKey,
      response.refreshToken
    );

    localStorage.setItem(
      this.currentUserKey,
      JSON.stringify(response.user)
    );
  }
}