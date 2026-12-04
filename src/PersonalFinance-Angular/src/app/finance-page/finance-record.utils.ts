import { FinanceEntry, FinanceGroup, MonthlyProjection } from '../models/finance.models';
import { FinanceSection, FinanceRow, financeAccounts } from './finance-page.types';
import { dateValue, formatMonth } from './finance-page.utils';

export function isFinanceEntry(row: FinanceRow): row is FinanceEntry {
  return 'grupoId' in row;
}

export function isRecurringTemplate(
  row: FinanceEntry,
  section: FinanceSection,
  projection: MonthlyProjection | null,
): boolean {
  if (section.recurring) {
    return true;
  }
  return (
    projection !== null &&
    [...projection.ganhosRecorrentes, ...projection.gastosRecorrentes].includes(row)
  );
}

export function isIncomeEntry(
  row: FinanceEntry,
  section: FinanceSection,
  projection: MonthlyProjection | null,
): boolean {
  if (section.income !== undefined) {
    return section.income;
  }
  if (row.ganhoRecorrenteId != null) {
    return true;
  }
  if (
    row.gastoRecorrenteId != null ||
    'gastoParcelaInicialId' in row ||
    'totalParcelas' in row
  ) {
    return false;
  }

  return (
    projection !== null &&
    [...projection.ganhos, ...projection.ganhosRecorrentes].some(
      (entry) =>
        entry.id === row.id && entry.grupoId === row.grupoId && entry.descricao === row.descricao,
    )
  );
}

export function rowStatus(
  row: FinanceRow,
  section: FinanceSection,
  projection: MonthlyProjection | null,
): string {
  if (!isFinanceEntry(row)) {
    return 'Recorrente';
  }
  if (!('recebido' in row)) {
    return isRecurringTemplate(row, section, projection) && section.kind === 'planning'
      ? 'Não lançado'
      : 'Recorrente';
  }
  if (isRecurringTemplate(row, section, projection)) {
    return 'Recorrente';
  }
  if (!row.recebido) {
    return 'Pendente';
  }
  return isIncomeEntry(row, section, projection) ? 'Recebido' : 'Pago';
}

export function rowStatusSeverity(
  row: FinanceRow,
  section: FinanceSection,
  projection: MonthlyProjection | null,
): 'success' | 'warn' | 'info' {
  if (
    !isFinanceEntry(row) ||
    !('recebido' in row) ||
    isRecurringTemplate(row, section, projection)
  ) {
    return 'info';
  }
  return row.recebido ? 'success' : 'warn';
}

export function isInstallment(
  row: FinanceRow,
  rows: FinanceRow[],
  projection: MonthlyProjection | null,
): boolean {
  if (!isFinanceEntry(row)) {
    return false;
  }

  const projectionExpenses = projection
    ? [...projection.gastos, ...projection.gastosRecorrentes]
    : [];
  return (
    (row.totalParcelas ?? row.quantidadeParcelas ?? 1) > 1 ||
    row.gastoParcelaInicialId != null ||
    rows.some(
      (candidate) => isFinanceEntry(candidate) && candidate.gastoParcelaInicialId === row.id,
    ) ||
    projectionExpenses.some((candidate) => candidate.gastoParcelaInicialId === row.id)
  );
}

export function installmentLabel(row: FinanceEntry): string {
  const current = row.atualParcela ?? (row.gastoParcelaInicialId == null ? 1 : null);
  const total = row.totalParcelas ?? row.quantidadeParcelas;
  return current !== null && total ? `Parcela ${current}/${total}` : 'Parcelada';
}

export function expenseInstallments(row: FinanceEntry, rows: FinanceRow[]): FinanceEntry[] {
  const rootId = row.gastoParcelaInicialId ?? row.id;
  const installments = rows.filter(
    (candidate): candidate is FinanceEntry =>
      isFinanceEntry(candidate) &&
      (candidate.id === rootId || candidate.gastoParcelaInicialId === rootId),
  );
  if (!isInstallment(row, installments, null)) {
    return [];
  }

  return installments.sort((left, right) => {
    const leftNumber = left.atualParcela ?? (left.id === rootId ? 1 : left.id);
    const rightNumber = right.atualParcela ?? (right.id === rootId ? 1 : right.id);
    return leftNumber - rightNumber;
  });
}

export function groupExpenseRows(rows: FinanceRow[]): FinanceEntry[] {
  const regularEntries: FinanceEntry[] = [];
  const installmentGroups = new Map<number, FinanceEntry[]>();

  for (const row of rows) {
    if (!isFinanceEntry(row)) {
      continue;
    }

    if (!isInstallment(row, rows, null)) {
      regularEntries.push(row);
      continue;
    }

    const rootId = row.gastoParcelaInicialId ?? row.id;
    const group = installmentGroups.get(rootId) ?? [];
    group.push(row);
    installmentGroups.set(rootId, group);
  }

  const representatives = Array.from(installmentGroups, ([rootId, installments]) => {
    const root = installments.find((entry) => entry.id === rootId);
    if (root) {
      return root;
    }

    return installments.sort((left, right) => {
      const leftNumber = left.atualParcela ?? left.id;
      const rightNumber = right.atualParcela ?? right.id;
      return leftNumber - rightNumber;
    })[0];
  });

  return [...regularEntries, ...representatives];
}

export function rowGroup(row: FinanceRow, groups: FinanceGroup[]): string {
  return isFinanceEntry(row)
    ? (groups.find((group) => group.id === row.grupoId)?.nome ?? '—')
    : '—';
}

export function rowAccount(row: FinanceRow): string {
  if (!isFinanceEntry(row)) {
    return '—';
  }
  return financeAccounts.find((option) => option.value === row.contaMovimentada)?.label ?? '—';
}

export function rowPeriod(row: FinanceRow, section: FinanceSection): string {
  if (!isFinanceEntry(row)) {
    return '—';
  }
  if (section.recurring) {
    const start = dateValue(row.inicioMesAno);
    const end = dateValue(row.fimMesAno);
    if (start && end) {
      return `${formatMonth(start)} até ${formatMonth(end)}`;
    }
    if (start) {
      return `A partir de ${formatMonth(start)}`;
    }
    return 'Sem data definida';
  }

  const date = dateValue(row.mesAno);
  return date ? formatMonth(date) : '—';
}

export function isRecurringEntry(
  row: FinanceEntry,
  section: FinanceSection,
  projection: MonthlyProjection | null,
): boolean {
  return (
    isRecurringTemplate(row, section, projection) ||
    row.ganhoRecorrenteId != null ||
    row.gastoRecorrenteId != null
  );
}

export function detailPeriod(
  row: FinanceEntry,
  section: FinanceSection,
  projection: MonthlyProjection | null,
): string {
  if (isRecurringTemplate(row, section, projection)) {
    const start = dateValue(row.inicioMesAno);
    const end = dateValue(row.fimMesAno);
    if (start && end) {
      return `${formatMonth(start)} até ${formatMonth(end)}`;
    }
    if (start) {
      return `A partir de ${formatMonth(start)}`;
    }
    return 'Sem data definida';
  }

  const date = dateValue(row.mesAno);
  return date ? formatMonth(date) : '—';
}
