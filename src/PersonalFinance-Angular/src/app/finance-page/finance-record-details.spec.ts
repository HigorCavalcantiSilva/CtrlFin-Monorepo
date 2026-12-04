import { TestBed } from '@angular/core/testing';
import { describe, expect, it } from 'vitest';
import { FinanceEntry } from '../models/finance.models';
import { FinanceRecordDetails } from './finance-record-details';
import { financeSections } from './finance-page.types';

describe('FinanceRecordDetails', () => {
  it('renders installments in order with actions for each installment', async () => {
    await TestBed.configureTestingModule({ imports: [FinanceRecordDetails] }).compileComponents();
    const fixture = TestBed.createComponent(FinanceRecordDetails);
    const first: FinanceEntry = {
      id: 10,
      grupoId: 1,
      descricao: 'Notebook',
      valor: 500,
      recebido: false,
      contaMovimentada: 0,
      ativo: true,
      mesAno: '2026-01-01',
      atualParcela: 1,
      totalParcelas: 3,
    };
    const second: FinanceEntry = {
      ...first,
      id: 11,
      recebido: true,
      mesAno: '2026-02-01',
      atualParcela: 2,
      gastoParcelaInicialId: first.id,
    };
    const third: FinanceEntry = {
      ...first,
      id: 12,
      mesAno: '2026-03-01',
      atualParcela: 3,
      gastoParcelaInicialId: first.id,
    };

    fixture.componentRef.setInput('section', financeSections.gastos);
    fixture.componentRef.setInput('item', first);
    fixture.componentRef.setInput('rows', [third, first, second]);
    fixture.detectChanges();

    const rows = Array.from(
      fixture.nativeElement.querySelectorAll('.installment-schedule-table tbody tr'),
    ) as HTMLTableRowElement[];
    const actions = Array.from(
      fixture.nativeElement.querySelectorAll('.installment-action'),
    ) as HTMLButtonElement[];

    expect(rows.map((row) => row.cells[0].textContent?.trim())).toEqual([
      'Parcela 1/3',
      'Parcela 2/3',
      'Parcela 3/3',
    ]);
    expect(actions.map((button) => button.textContent?.trim())).toEqual([
      'Marcar pago',
      'Desfazer pagamento',
      'Marcar pago',
    ]);
  });
});
