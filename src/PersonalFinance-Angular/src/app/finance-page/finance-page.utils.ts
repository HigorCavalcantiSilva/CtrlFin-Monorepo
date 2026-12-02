import { MonthlyProjection } from '../models/finance.models';

export function parseFinanceError(error: unknown): string {
  if (typeof error === 'object' && error !== null && 'error' in error) {
    const body = error.error;
    if (typeof body === 'object' && body !== null && 'mensagem' in body) {
      const message = body.mensagem;
      if (typeof message === 'string' && message.length > 0) {
        return message;
      }
    }
    if (typeof body === 'string' && body.length > 0) {
      return body;
    }
    if ('status' in error && error.status === 0) {
      return 'Não foi possível conectar à API. O servidor pode estar iniciando; aguarde alguns segundos e tente novamente.';
    }
    if ('status' in error && typeof error.status === 'number') {
      return `A API respondeu com erro HTTP ${error.status}. Verifique se o serviço está ativo e tente novamente.`;
    }
  }

  if (error instanceof Error) {
    return error.message;
  }

  return 'Não foi possível concluir a operação. Tente novamente.';
}

export function dateValue(value: string | null | undefined): Date | null {
  if (!value) {
    return null;
  }

  const parsed = new Date(value);
  return Number.isNaN(parsed.getTime()) ? null : parsed;
}

export function toApiDate(value: Date | null): string | null {
  if (!value) {
    return null;
  }

  const month = String(value.getMonth() + 1).padStart(2, '0');
  const day = String(value.getDate()).padStart(2, '0');
  return `${value.getFullYear()}-${month}-${day}T00:00:00`;
}

export function formatCurrency(value: number | null | undefined): string {
  return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(value ?? 0);
}

export function formatMonth(date: Date): string {
  return new Intl.DateTimeFormat('pt-BR', { month: 'short', year: 'numeric' })
    .format(date)
    .replace('.', '');
}

export function periodLabel(month: Pick<MonthlyProjection, 'mes' | 'ano'>): string {
  return new Intl.DateTimeFormat('pt-BR', { month: 'short' })
    .format(new Date(month.ano, month.mes - 1, 1))
    .replace('.', '');
}
