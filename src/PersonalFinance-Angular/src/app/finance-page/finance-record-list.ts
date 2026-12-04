import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { FinanceEntry, FinanceGroup, MonthlyProjection } from '../models/finance.models';
import { FinanceIcon } from '../shared/finance-icon';
import { FinanceSection, FinanceRow } from './finance-page.types';
import { formatCurrency } from './finance-page.utils';
import {
  expenseInstallments,
  groupExpenseRows,
  installmentLabel,
  isFinanceEntry,
  isInstallment,
  rowAccount,
  rowGroup,
  rowPeriod,
  rowStatus,
  rowStatusSeverity,
} from './finance-record.utils';

@Component({
  selector: 'app-finance-record-list',
  imports: [FinanceIcon, RouterLink, TableModule, TagModule],
  templateUrl: './finance-record-list.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FinanceRecordList {
  readonly section = input.required<FinanceSection>();
  readonly rows = input<FinanceRow[]>([]);
  readonly groups = input<FinanceGroup[]>([]);
  readonly projection = input<MonthlyProjection | null>(null);
  readonly loading = input(false);
  readonly error = input<string | null>(null);

  readonly edit = output<FinanceRow>();
  readonly remove = output<FinanceRow>();
  readonly details = output<FinanceRow>();

  protected readonly searchTerm = signal('');

  protected readonly visibleRows = computed(() => {
    const term = this.searchTerm().trim().toLocaleLowerCase('pt-BR');
    const rows = this.section().key === 'gastos' ? groupExpenseRows(this.rows()) : this.rows();
    return rows
      .filter((row) => {
        if (!term || this.rowName(row).toLocaleLowerCase('pt-BR').includes(term)) {
          return true;
        }

        return (
          this.section().key === 'gastos' &&
          this.isEntry(row) &&
          expenseInstallments(row, this.rows()).some((installment) =>
            installment.descricao.toLocaleLowerCase('pt-BR').includes(term),
          )
        );
      })
      .sort((left, right) => {
        if (this.section().key !== 'gastos' || !this.isEntry(left) || !this.isEntry(right)) {
          return 0;
        }

        const leftRootId = left.gastoParcelaInicialId ?? left.id;
        const rightRootId = right.gastoParcelaInicialId ?? right.id;
        return leftRootId - rightRootId;
      });
  });

  protected readonly icons = {
    arrowDownLeft: 'arrow-down-left',
    arrowUpRight: 'arrow-up-right',
    exclamationTriangle: 'exclamation-triangle',
    folder: 'folder',
    inbox: 'inbox',
    pencil: 'pencil',
    search: 'search',
    trash: 'trash',
  } as const;

  protected formatCurrency = formatCurrency;

  protected rowName(row: FinanceRow): string {
    return 'nome' in row ? row.nome : row.descricao;
  }

  protected rowGroup(row: FinanceRow): string {
    return rowGroup(row, this.groups());
  }

  protected rowValue(row: FinanceRow): number | null {
    return this.isEntry(row) ? row.valor : null;
  }

  protected rowPeriod(row: FinanceRow): string {
    return rowPeriod(row, this.section());
  }

  protected rowAccount(row: FinanceRow): string {
    return rowAccount(row);
  }

  protected rowStatus(row: FinanceRow): string {
    return rowStatus(row, this.section(), this.projection());
  }

  protected rowStatusSeverity(row: FinanceRow): 'success' | 'warn' | 'info' {
    return rowStatusSeverity(row, this.section(), this.projection());
  }

  protected isInstallment(row: FinanceRow): boolean {
    return isInstallment(row, this.rows(), this.projection());
  }

  protected installmentLabel(row: FinanceRow): string {
    return isFinanceEntry(row) ? installmentLabel(row) : '';
  }

  protected installmentSummary(row: FinanceRow): string {
    if (!isFinanceEntry(row)) {
      return '';
    }

    const count = expenseInstallments(row, this.rows()).length;
    return count > 1 ? `${count} parcelas` : installmentLabel(row);
  }

  protected isEntry(row: FinanceRow): row is FinanceEntry {
    return isFinanceEntry(row);
  }

  protected onSearch(event: Event): void {
    if (event.target instanceof HTMLInputElement) {
      this.searchTerm.set(event.target.value);
    }
  }

  protected openDetails(row: FinanceRow): void {
    this.details.emit(row);
  }

  protected editRow(row: FinanceRow, event: Event): void {
    event.stopPropagation();
    this.edit.emit(row);
  }

  protected deleteRow(row: FinanceRow, event: Event): void {
    event.stopPropagation();
    this.remove.emit(row);
  }

}
