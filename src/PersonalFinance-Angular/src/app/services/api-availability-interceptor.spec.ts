import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { apiAvailabilityInterceptor } from './api-availability-interceptor';
import { ApiConnectionStatusService } from './api-connection-status';

describe('apiAvailabilityInterceptor', () => {
  let http: HttpClient;
  let httpTesting: HttpTestingController;
  let connectionStatus: ApiConnectionStatusService;

  beforeEach(() => {
    vi.useFakeTimers();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([apiAvailabilityInterceptor])),
        provideHttpClientTesting(),
      ],
    });

    http = TestBed.inject(HttpClient);
    httpTesting = TestBed.inject(HttpTestingController);
    connectionStatus = TestBed.inject(ApiConnectionStatusService);
  });

  afterEach(() => {
    httpTesting.verify();
    vi.useRealTimers();
  });

  it('shows a waking notice for a slow request and clears it on success', () => {
    http.get('/api/test').subscribe();

    vi.advanceTimersByTime(3000);
    expect(connectionStatus.state()).toBe('waking');

    httpTesting.expectOne('/api/test').flush({ ok: true });
    expect(connectionStatus.state()).toBe('idle');
  });

  it('retries a failed GET once and reports when the retry also fails', () => {
    let responseError: unknown;
    http.get('/api/test').subscribe({ error: (error: unknown) => (responseError = error) });

    httpTesting.expectOne('/api/test').flush('Starting', {
      status: 503,
      statusText: 'Service Unavailable',
    });
    vi.advanceTimersByTime(3000);

    httpTesting.expectOne('/api/test').flush('Still unavailable', {
      status: 503,
      statusText: 'Service Unavailable',
    });

    expect(responseError).toBeTruthy();
    expect(connectionStatus.state()).toBe('unavailable');
  });

  it('does not retry a write request after a connection failure', () => {
    let responseError: unknown;
    http.post('/api/test', {}).subscribe({ error: (error: unknown) => (responseError = error) });

    httpTesting.expectOne('/api/test').flush('Unavailable', {
      status: 503,
      statusText: 'Service Unavailable',
    });

    httpTesting.expectNone('/api/test');
    expect(responseError).toBeTruthy();
    expect(connectionStatus.state()).toBe('unavailable');
  });
});
