import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, finalize, retry, throwError, timer } from 'rxjs';
import { ApiConnectionStatusService, isWakeUpFailure } from './api-connection-status';

export const apiAvailabilityInterceptor: HttpInterceptorFn = (request, next) => {
  const connectionStatus = inject(ApiConnectionStatusService);
  connectionStatus.beginRequest();

  return next(request).pipe(
    retry({
      count: request.method === 'GET' ? 1 : 0,
      delay: (error: unknown) =>
        request.method === 'GET' && isWakeUpFailure(error)
          ? timer(3000)
          : throwError(() => error),
    }),
    catchError((error: unknown) => {
      connectionStatus.reportFailure(error);
      return throwError(() => error);
    }),
    finalize(() => connectionStatus.endRequest()),
  );
};
