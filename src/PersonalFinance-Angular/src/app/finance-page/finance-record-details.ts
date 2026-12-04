import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { DialogModule } from 'primeng/dialog';
import { InputNumberModule } from 'primeng/inputnumber';
import { TagModule } from 'primeng/tag';
import { FinanceEntry, FinanceGroup, MonthlyProjection } from '../models/finance.models';
import { FinanceIcon } from '../shared/finance-icon';
import { FinanceSection, FinanceRow } from './finance-page.types';
import { formatCurrency } from './finance-page.utils';
import {
  detailPeriod,
  expenseInstallments,
  installmentLabel,
  isFinanceEntry,
  isInstallment,
  isIncomeEntry,
  isRecurringEntry,
  isRecurringTemplate,
  rowAccount,
  rowGroup,
  rowStatus,
  rowStatusSeverity,
} from './finance-record.utils';

@Component({
  selector: 'app-finance-record-details',
  imports: [DialogModule, FinanceIcon, InputNumberModule, ReactiveFormsModule, TagModule],
  templateUrl: './finance-record-details.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FinanceRecordDetails {
  readonly item = input<FinanceRow | null>(null);
  readonly section = input.required<FinanceSection>();
  readonly groups = input<FinanceGroup[]>([]);
  readonly rows = input<FinanceRow[]>([]);
  readonly projection = input<MonthlyProjection | null>(null);
  readonly savingStatus = input(false);

  readonly close = output<void>();
  readonly changeStatus = output<FinanceEntry>();
  readonly editEntry = output<FinanceEntry>();
  readonly removeEntry = output<FinanceEntry>();
  readonly editRecurringValue = output<{ entry: FinanceEntry; value: number }>();

  protected readonly editingValue = signal(false);
  protected readonly installmentRows = computed(() => {
    const item = this.item();
    if (this.section().key !== 'gastos' || !item || !isFinanceEntry(item)) {
      return [];
    }

    return expenseInstallments(item, this.rows());
  });
  readonly savingValue = input(false);
  protected readonly valueControl = new FormControl<number | null>(null, [
    Validators.required,
    Validators.min(0.01),
  ]);
  protected readonly icons = {
    arrowDownLeft: 'arrow-down-left',
    arrowUpRight: 'arrow-up-right',
    folder: 'folder',
    pencil: 'pencil',
    trash: 'trash',
  } as const;

  protected readonly title = computed(() => {
    const item = this.item();
    return item ? `Detalhes: ${this.rowName(item)}` : 'Detalhes do registro';
  });

  protected readonly selectedMonthLabel = computed(() => {
    const projection = this.projection();
    if (!projection) {
      return '';
    }

    return new Date(projection.ano, projection.mes - 1, 1).toLocaleDateString('pt-BR', {
      month: 'long',
      year: 'numeric',
    });
  });

  protected formatCurrency = formatCurrency;

  protected rowName(row: FinanceRow): string {
    return 'nome' in row ? row.nome : row.descricao;
  }

  protected isGroup(row: FinanceRow): row is FinanceGroup {
    return 'nome' in row;
  }

  protected rowGroup(row: FinanceEntry): string {
    return rowGroup(row, this.groups());
  }

  protected rowAccount(row: FinanceEntry): string {
    return rowAccount(row);
  }

  protected isIncomeEntry(row: FinanceEntry): boolean {
    return isIncomeEntry(row, this.section(), this.projection());
  }

  protected rowStatus(row: FinanceEntry): string {
    return rowStatus(row, this.section(), this.projection());
  }

  protected rowStatusSeverity(row: FinanceEntry): 'success' | 'warn' | 'info' {
    return rowStatusSeverity(row, this.section(), this.projection());
  }

  protected detailPeriod(row: FinanceEntry): string {
    return detailPeriod(row, this.section(), this.projection());
  }

  protected isRecurringEntry(row: FinanceEntry): boolean {
    return isRecurringEntry(row, this.section(), this.projection());
  }

  protected isInstallment(row: FinanceEntry): boolean {
    return isInstallment(row, this.rows(), this.projection());
  }

  protected installmentLabel(row: FinanceEntry): string {
    return installmentLabel(row);
  }

  protected canChangeStatus(row: FinanceEntry): boolean {
    return !this.isRecurringTemplate(row) || this.section().kind === 'planning';
  }

  protected statusActionLabel(row: FinanceEntry): string {
    const isIncome = this.isIncomeEntry(row);
    const action = isIncome ? 'recebimento' : 'pagamento';
    if (this.isRecurringTemplate(row)) {
      return `Marcar como ${isIncome ? 'recebido' : 'pago'}`;
    }
    return row.recebido
      ? `Desfazer ${action}`
      : `Marcar como ${isIncome ? 'recebido' : 'pago'}`;
  }

  protected requestStatusChange(row: FinanceRow): void {
    if (this.isEntry(row)) {
      this.changeStatus.emit(row);
    }
  }

  protected requestEdit(row: FinanceEntry): void {
    this.editEntry.emit(row);
  }

  protected requestRemove(row: FinanceEntry): void {
    this.removeEntry.emit(row);
  }

  protected openValueEditor(row: FinanceEntry): void {
    this.valueControl.setValue(row.valor);
    this.valueControl.markAsUntouched();
    this.editingValue.set(true);
  }

  protected cancelValueEdit(): void {
    this.editingValue.set(false);
    this.valueControl.reset(null);
  }

  protected closeDetails(): void {
    this.cancelValueEdit();
    this.close.emit();
  }

  protected saveRecurringValue(row: FinanceEntry): void {
    this.valueControl.markAsTouched();
    const value = this.valueControl.value;
    if (this.valueControl.invalid || value === null) {
      return;
    }

    this.editRecurringValue.emit({ entry: row, value });
  }

  protected isEntry(row: FinanceRow): row is FinanceEntry {
    return isFinanceEntry(row);
  }

  protected isRecurringTemplate(row: FinanceEntry): boolean {
    return isRecurringTemplate(row, this.section(), this.projection());
  }
}
