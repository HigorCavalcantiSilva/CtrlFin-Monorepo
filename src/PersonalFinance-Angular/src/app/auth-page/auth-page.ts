import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../services/auth-service';
import { authErrorMessage } from '../services/auth-error';

@Component({
  selector: 'app-auth-page',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './auth-page.html',
  styleUrl: './auth-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AuthPage {
  private readonly auth = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly registering = signal(false);
  protected readonly submitting = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly loginForm = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    senha: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    permanecerConectado: new FormControl(false, { nonNullable: true }),
  });

  protected readonly registerForm = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    senha: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    confirmacaoSenha: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    permanecerConectado: new FormControl(false, { nonNullable: true }),
  });

  protected setMode(registering: boolean): void {
    this.registering.set(registering);
    this.error.set(null);
  }

  protected signIn(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.error.set(null);
    this.auth
      .signIn(this.loginForm.getRawValue())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.goToFinancePage(),
        error: (error: unknown) => {
          this.error.set(authErrorMessage(error));
          this.submitting.set(false);
        },
        complete: () => this.submitting.set(false),
      });
  }

  protected register(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    const request = this.registerForm.getRawValue();
    if (request.senha !== request.confirmacaoSenha) {
      this.error.set('A confirmação de senha não confere.');
      return;
    }

    this.submitting.set(true);
    this.error.set(null);
    this.auth
      .register(request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.goToFinancePage(),
        error: (error: unknown) => {
          this.error.set(authErrorMessage(error));
          this.submitting.set(false);
        },
        complete: () => this.submitting.set(false),
      });
  }

  private goToFinancePage(): void {
    const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
    const safeReturnUrl =
      returnUrl?.startsWith('/') && !returnUrl.startsWith('//') && !returnUrl.startsWith('/\\')
        ? returnUrl
        : '/planejamento';
    void this.router.navigateByUrl(safeReturnUrl);
  }
}
