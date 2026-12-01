import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from './auth-service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  return next(request).pipe(
    catchError((error: unknown) => {
      const isPublicAuthRequest =
        request.url.endsWith('/Autenticacao/Entrar') ||
        request.url.endsWith('/Autenticacao/Cadastrar') ||
        request.url.endsWith('/Autenticacao/Me');

      if (error instanceof HttpErrorResponse && error.status === 401 && !isPublicAuthRequest) {
        auth.clearLocalSession();
        void router.navigate(['/login'], { queryParams: { returnUrl: router.url } });
      }

      return throwError(() => error);
    }),
  );
};
