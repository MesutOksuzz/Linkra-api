import { HttpClient } from '@angular/common/http';
import { computed ,inject, Service, signal } from '@angular/core';
import { Router } from '@angular/router';
import {finalize, map, Observable, shareReplay, tap } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { AuthResponse, LoginRequest, RegisterRequest, UserResponse } from '../models/auth.models';

const ACCESS_TOKEN_KEY = 'linkra.accessToken';
const REFRESH_TOKEN_KEY = 'linkra.refreshToken';
const USER_KEY = 'linkra.user';

@Service()
export class Auth {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly baseUrl = '/api/Auth';

  private readonly user = signal<UserResponse | null>(this.loadUser());
  readonly currentUser = this.user.asReadonly();
  readonly isLoggedIn = computed(() => this.user() !== null);

  private refreshInProgress$: Observable<string> | null = null;

  register(request: RegisterRequest): Observable<ApiResponse<UserResponse>> {
    return this.http.post<ApiResponse<UserResponse>>(`${this.baseUrl}/register`, request);
  }

  login(request: LoginRequest): Observable<ApiResponse<AuthResponse>> {
    return this.http
      .post<ApiResponse<AuthResponse>>(`${this.baseUrl}/login`, request)
      .pipe(tap((result) => this.saveSession(result.response!)));
  }
  me(): Observable<ApiResponse<UserResponse>> {
    return this.http.get<ApiResponse<UserResponse>>(`${this.baseUrl}/me`);
  }
  refreshAccessToken(): Observable<string> {
    if (!this.refreshInProgress$) {
      const refreshToken = this.getRefreshToken();

      this.refreshInProgress$ = this.http
        .post<ApiResponse<AuthResponse>>(`${this.baseUrl}/refresh`, { refreshToken })
        .pipe(
          tap((result) => this.saveSession(result.response!)),
          map((result) => result.response!.accessToken),
          finalize(() => (this.refreshInProgress$ = null)),
          shareReplay(1),
        );
    }
    return this.refreshInProgress$;
  }
  logout(): void {
    const refreshToken = this.getRefreshToken();

    this.clearSession();
    this.router.navigate(['/login']);

    if (refreshToken) {
      this.http.post(`${this.baseUrl}/logout`, { refreshToken }).subscribe({ error: () => {} });
    }
  }

  getAccessToken(): string | null {
    return localStorage.getItem(ACCESS_TOKEN_KEY);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(REFRESH_TOKEN_KEY);
  }

  private saveSession(auth: AuthResponse): void {
    localStorage.setItem(ACCESS_TOKEN_KEY, auth.accessToken);
    localStorage.setItem(REFRESH_TOKEN_KEY, auth.refreshToken);
    localStorage.setItem(USER_KEY, JSON.stringify(auth.user));
    this.user.set(auth.user);
  }

  private clearSession(): void {
    localStorage.removeItem(ACCESS_TOKEN_KEY);
    localStorage.removeItem(REFRESH_TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    this.user.set(null);
  }

  private loadUser(): UserResponse | null {
    const json = localStorage.getItem(USER_KEY);
    return json ? (JSON.parse(json) as UserResponse) : null;
  }
}
