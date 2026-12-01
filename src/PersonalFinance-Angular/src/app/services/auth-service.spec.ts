import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { AuthService } from './auth-service';

describe('AuthService', () => {
  let auth: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    auth = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('creates a cookie-backed login session through the configured API route', () => {
    const user = { id: 7, email: 'pessoa@example.com' };
    let result: typeof user | undefined;

    auth
      .signIn({ email: user.email, senha: 'segredo', permanecerConectado: true })
      .subscribe((value) => (result = value));

    const request = http.expectOne('/api/Autenticacao/Entrar');
    expect(request.request.method).toBe('POST');
    expect(request.request.body.permanecerConectado).toBe(true);
    request.flush({ codigo: 200, mensagem: '', dados: user });

    expect(result).toEqual(user);
    expect(auth.currentUser()).toEqual(user);
  });

  it('treats an expired or missing cookie as an unauthenticated session', () => {
    let result: unknown;
    auth.checkSession().subscribe((value) => (result = value));

    http
      .expectOne('/api/Autenticacao/Me')
      .flush({ codigo: 401, mensagem: 'Não autenticado', dados: null }, {
        status: 401,
        statusText: 'Unauthorized',
      });

    expect(result).toBeNull();
    expect(auth.currentUser()).toBeNull();
  });
});
