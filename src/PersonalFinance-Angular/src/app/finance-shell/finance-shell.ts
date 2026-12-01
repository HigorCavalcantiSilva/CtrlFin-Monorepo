import {
  ChangeDetectionStrategy,
  Component,
  computed,
  DestroyRef,
  inject,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../services/auth-service';
import { authErrorMessage } from '../services/auth-error';

@Component({
  selector: 'app-finance-shell',
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './finance-shell.html',
  styleUrl: './finance-shell.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FinanceShell {
  protected readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly menuOpen = signal(false);
  protected readonly desktopSidebarHidden = signal(false);
  protected readonly loggingOut = signal(false);
  protected readonly logoutError = signal<string | null>(null);
  protected readonly userInitial = computed(
    () => this.auth.currentUser()?.email.slice(0, 1).toUpperCase() ?? 'U',
  );
  protected readonly todayLabel = new Intl.DateTimeFormat('pt-BR', {
    weekday: 'short',
    day: '2-digit',
    month: 'long',
  }).format(new Date());

  protected readonly navigation = [
    { label: 'Planejamento', route: '/planejamento', icon: '◷' },
    { label: 'Ganhos', route: '/ganhos', icon: '↙' },
    { label: 'Ganhos recorrentes', route: '/ganhos-recorrentes', icon: '↻' },
    { label: 'Gastos', route: '/gastos', icon: '↗' },
    { label: 'Gastos recorrentes', route: '/gastos-recorrentes', icon: '◷' },
    { label: 'Grupos', route: '/grupos', icon: '◎' },
    { label: 'Configurações', route: '/configuracoes', icon: '⚙' },
  ];

  protected get menuExpanded(): boolean {
    return window.matchMedia?.('(max-width: 900px)').matches
      ? this.menuOpen()
      : !this.desktopSidebarHidden();
  }

  protected get menuSymbol(): string {
    return this.menuExpanded ? '×' : '☰';
  }

  protected get menuLabel(): string {
    return this.menuExpanded ? 'Recolher menu de navegação' : 'Abrir menu de navegação';
  }

  protected closeMenu(): void {
    this.menuOpen.set(false);
    this.desktopSidebarHidden.set(false);
  }

  protected toggleMenu(): void {
    if (window.matchMedia?.('(max-width: 900px)').matches) {
      this.menuOpen.update((open) => !open);
    } else {
      this.desktopSidebarHidden.update((hidden) => !hidden);
    }
  }

  protected logout(): void {
    this.loggingOut.set(true);
    this.logoutError.set(null);
    this.auth
      .signOut()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => void this.router.navigateByUrl('/login'),
        error: (error: unknown) => {
          this.logoutError.set(authErrorMessage(error));
          this.loggingOut.set(false);
        },
        complete: () => this.loggingOut.set(false),
      });
  }
}
