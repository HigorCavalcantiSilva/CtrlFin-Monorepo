import { HttpErrorResponse } from '@angular/common/http';
import { Injectable, signal } from '@angular/core';

export type ApiConnectionState = 'idle' | 'waking' | 'unavailable';

@Injectable({ providedIn: 'root' })
export class ApiConnectionStatusService {
  private activeRequests = 0;
  private slowRequestTimer: ReturnType<typeof setTimeout> | undefined;
  private readonly stateSignal = signal<ApiConnectionState>('idle');

  readonly state = this.stateSignal.asReadonly();

  beginRequest(): void {
    this.activeRequests += 1;
    if (this.activeRequests !== 1) {
      return;
    }

    this.stateSignal.set('idle');
    this.slowRequestTimer = setTimeout(() => {
      this.slowRequestTimer = undefined;
      if (this.activeRequests > 0) {
        this.stateSignal.set('waking');
      }
    }, 3000);
  }

  reportFailure(error: unknown): void {
    if (isWakeUpFailure(error)) {
      this.stateSignal.set('unavailable');
    }
  }

  endRequest(): void {
    this.activeRequests = Math.max(0, this.activeRequests - 1);
    if (this.activeRequests > 0) {
      return;
    }

    if (this.slowRequestTimer !== undefined) {
      clearTimeout(this.slowRequestTimer);
      this.slowRequestTimer = undefined;
    }

    if (this.stateSignal() === 'waking') {
      this.stateSignal.set('idle');
    }
  }

  dismiss(): void {
    this.stateSignal.set('idle');
  }
}

export function isWakeUpFailure(error: unknown): error is HttpErrorResponse {
  return error instanceof HttpErrorResponse && [0, 502, 503, 504].includes(error.status);
}
