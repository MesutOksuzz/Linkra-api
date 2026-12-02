import { HttpErrorResponse, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { Auth } from '../services/auth';

const ANONYMOUS_URLS = ['/api/Auth/login', '/api/Auth/register', '/api/Auth/refresh', '/api/Auth/logout'];

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  if (ANONYMOUS_URLS.some((url) => req.url.startsWith(url))) {
    return next(req);
  }

  const auth = inject(Auth);
  const token = auth.getAccessToken();

  return next(token ? withToken(req, token) : req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status !== 401 || !auth.getRefreshToken()) {
        return throwError(() => error);
      }

      return auth.refreshAccessToken().pipe(
        catchError((refreshError) => {
          auth.logout();
          return throwError(() => refreshError);
        }),
        switchMap((newToken) => next(withToken(req, newToken))),
      );
    }),
  );
};

function withToken(req: HttpRequest<unknown>, token: string): HttpRequest<unknown> {
  return req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
}
