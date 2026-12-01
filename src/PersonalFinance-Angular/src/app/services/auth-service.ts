import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { Observable, of, shareReplay, tap, throwError, catchError, map } from 'rxjs';
import { ApiResponse } from '../models/finance.models';
import { AuthUser, LoginRequest, RegisterRequest } from '../models/auth.models';
import { apiUrl } from './api-url';

function unwrap<T>(response: ApiResponse<T>): T {
  if (response.codigo < 200 || response.codigo >= 300 || response.dados === null) {
    throw new Error(response.mensagem || 'A API retornou uma resposta sem dados.');
  }
  return response.dados;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private sessionRequest: Observable<AuthUser | null> | null = null;

  readonly currentUser = signal<AuthUser | null>(null);

  checkSession(): Observable<AuthUser | null> {
    const currentUser = this.currentUser();
    if (currentUser) {
      return of(currentUser);
    }

    if (!this.sessionRequest) {
      this.sessionRequest = this.http
        .get<ApiResponse<AuthUser>>(apiUrl('/Autenticacao/Me'))
        .pipe(
          map(unwrap),
          tap((user) => this.currentUser.set(user)),
          catchError((error: unknown) => {
            this.sessionRequest = null;
            if (error instanceof HttpErrorResponse && error.status === 401) {
              this.currentUser.set(null);
              return of(null);
            }
            return throwError(() => error);
          }),
          shareReplay({ bufferSize: 1, refCount: false }),
        );
    }

    return this.sessionRequest;
  }

  signIn(request: LoginRequest): Observable<AuthUser> {
    return this.http
      .post<ApiResponse<AuthUser>>(apiUrl('/Autenticacao/Entrar'), request)
      .pipe(map(unwrap), tap((user) => this.currentUser.set(user)));
  }

  register(request: RegisterRequest): Observable<AuthUser> {
    return this.http
      .post<ApiResponse<AuthUser>>(apiUrl('/Autenticacao/Cadastrar'), request)
      .pipe(map(unwrap), tap((user) => this.currentUser.set(user)));
  }

  signOut(): Observable<string> {
    return this.http
      .post<ApiResponse<string>>(apiUrl('/Autenticacao/Sair'), {})
      .pipe(
        map(unwrap),
        tap(() => {
          this.currentUser.set(null);
          this.sessionRequest = of(null);
        }),
      );
  }

  clearLocalSession(): void {
    this.currentUser.set(null);
    this.sessionRequest = of(null);
  }
}
