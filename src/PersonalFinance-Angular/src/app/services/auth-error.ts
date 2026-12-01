import { HttpErrorResponse } from '@angular/common/http';

export function authErrorMessage(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    const body = error.error;
    if (typeof body === 'object' && body !== null && 'mensagem' in body) {
      const message = body.mensagem;
      if (typeof message === 'string' && message.length > 0) {
        return message;
      }
    }

    if (error.status === 0) {
      return 'Não foi possível conectar à API. O servidor pode estar iniciando; aguarde alguns segundos e tente novamente.';
    }
    return `Não foi possível concluir a operação (HTTP ${error.status}).`;
  }

  if (error instanceof Error) {
    return error.message;
  }

  return 'Não foi possível concluir a operação. Tente novamente.';
}
