import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ApiConnectionStatusService } from './services/api-connection-status';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  template: `
    <router-outlet />
    @if (apiConnection.state() !== 'idle') {
      <aside
        class="api-connection-banner"
        [class.api-connection-banner--error]="apiConnection.state() === 'unavailable'"
        [attr.role]="apiConnection.state() === 'unavailable' ? 'alert' : 'status'"
        [attr.aria-live]="apiConnection.state() === 'unavailable' ? 'assertive' : 'polite'"
      >
        <span
          class="api-connection-banner__indicator"
          [class.api-connection-banner__indicator--error]="apiConnection.state() === 'unavailable'"
          aria-hidden="true"
        ></span>
        <div class="api-connection-banner__content">
          @if (apiConnection.state() === 'waking') {
            <strong>Acordando a API…</strong>
            <p>A conexão está demorando. Aguarde alguns segundos enquanto o serviço inicia.</p>
          } @else {
            <strong>A API ainda não respondeu</strong>
            <p>
              Ela pode estar iniciando no Render. Aguarde e tente novamente. Leituras são tentadas
              novamente automaticamente; antes de reenviar uma alteração, confira se foi salva.
              Se necessário, atualize a página (F5).
            </p>
          }
        </div>
        @if (apiConnection.state() === 'unavailable') {
          <button
            class="api-connection-banner__dismiss"
            type="button"
            aria-label="Fechar aviso de conexão"
            (click)="apiConnection.dismiss()"
          >
            Fechar
          </button>
        }
      </aside>
    }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  protected readonly apiConnection = inject(ApiConnectionStatusService);
}
