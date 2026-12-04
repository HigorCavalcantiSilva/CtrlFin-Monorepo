import { describe, expect, it } from 'vitest';
import { FinanceEntry, MonthlyProjection } from '../models/finance.models';
import { financeSections } from './finance-page.types';
import {
  expenseInstallments,
  groupExpenseRows,
  rowStatus,
  rowStatusSeverity,
} from './finance-record.utils';

describe('finance record presentation rules', () => {
  const income: FinanceEntry = {
    id: 1,
    grupoId: 1,
    descricao: 'Salário',
    valor: 3000,
    recebido: true,
    contaMovimentada: 0,
    ativo: true,
  };
  const expense: FinanceEntry = {
    id: 2,
    grupoId: 1,
    descricao: 'Aluguel',
    valor: 1200,
    recebido: false,
    contaMovimentada: 0,
    ativo: true,
    gastoParcelaInicialId: null,
    totalParcelas: 1,
  };
  const recurring: FinanceEntry = {
    id: 3,
    grupoId: 1,
    descricao: 'Internet',
    valor: 100,
    contaMovimentada: 0,
    ativo: true,
  };
  const projection: MonthlyProjection = {
    mes: 12,
    ano: 2026,
    ganhos: [income],
    ganhosRecorrentes: [],
    gastos: [expense],
    gastosRecorrentes: [recurring],
    totaisMes: null,
  };

  it('labels paid income, pending expenses, and recurring templates for the selected month', () => {
    expect(rowStatus(income, financeSections.planejamento, projection)).toBe('Recebido');
    expect(rowStatus(expense, financeSections.planejamento, projection)).toBe('Pendente');
    expect(rowStatus(recurring, financeSections.planejamento, projection)).toBe('Não lançado');
    expect(rowStatusSeverity(expense, financeSections.planejamento, projection)).toBe('warn');
  });

  it('shows one list row for an installment plan and returns its installments in order', () => {
    const first: FinanceEntry = {
      ...expense,
      id: 10,
      descricao: 'Notebook',
      atualParcela: 1,
      totalParcelas: 3,
    };
    const second: FinanceEntry = {
      ...first,
      id: 11,
      atualParcela: 2,
      gastoParcelaInicialId: first.id,
    };
    const third: FinanceEntry = {
      ...first,
      id: 12,
      atualParcela: 3,
      gastoParcelaInicialId: first.id,
    };
    const rows = [third, expense, first, second];

    expect(groupExpenseRows(rows).map((row) => row.id)).toEqual([expense.id, first.id]);
    expect(expenseInstallments(third, rows).map((row) => row.atualParcela)).toEqual([1, 2, 3]);
  });
});
