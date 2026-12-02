import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FinanceEntry, FinanceGroup, FgtsProjection, MonthlyProjection } from '../models/finance.models';
import { FinanceIcon } from '../shared/finance-icon';
import { financeSections } from './finance-page.types';
import { formatCurrency, periodLabel } from './finance-page.utils';
import { installmentLabel, isInstallment, rowAccount, rowGroup, rowStatus } from './finance-record.utils';

@Component({
  selector: 'app-finance-planning-dashboard',
  imports: [FinanceIcon, RouterLink],
  templateUrl: './finance-planning-dashboard.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FinancePlanningDashboard {
  readonly currentProjection = input<MonthlyProjection | null>(null);
  readonly futureProjections = input<MonthlyProjection[]>([]);
  readonly selectedPeriod = input(-1);
  readonly groups = input<FinanceGroup[]>([]);
  readonly fgtsProjection = input<FgtsProjection[]>([]);
  readonly currentFgtsBalance = input<number | null>(null);
  readonly fgtsError = input<string | null>(null);
  readonly showEmpty = input(false);

  readonly periodChange = output<number>();
  readonly entrySelected = output<FinanceEntry>();

  protected readonly icons = {
    arrowDownLeft: 'arrow-down-left',
    arrowUpRight: 'arrow-up-right',
    buildingColumns: 'building-columns',
    calendar: 'calendar',
    chartLine: 'chart-line',
    chartPie: 'chart-pie',
    dollar: 'dollar',
    infoCircle: 'info-circle',
    wallet: 'wallet',
  } as const;

  protected readonly projection = computed(() => {
    const period = this.selectedPeriod();
    return period < 0
      ? this.currentProjection()
      : (this.futureProjections()[period] ?? null);
  });

  protected readonly months = computed(() => {
    const current = this.currentProjection();
    return current ? [current, ...this.futureProjections()] : this.futureProjections();
  });

  protected readonly totals = computed(() => this.projection()?.totaisMes ?? null);
  protected readonly incomes = computed(() => {
    const month = this.projection();
    return month ? [...month.ganhos, ...month.ganhosRecorrentes] : [];
  });
  protected readonly expenses = computed(() => {
    const month = this.projection();
    return month ? [...month.gastos, ...month.gastosRecorrentes] : [];
  });
  protected readonly maximum = computed(() =>
    Math.max(
      1,
      ...this.months().flatMap((month) => [
        month.totaisMes?.valorTotalGanho ?? 0,
        month.totaisMes?.valorTotalGasto ?? 0,
      ]),
    ),
  );
  protected readonly monthlySurplus = computed(
    () => (this.totals()?.valorTotalGanho ?? 0) - (this.totals()?.valorTotalGasto ?? 0),
  );
  protected readonly selectedFgtsValue = computed(() => {
    const projection = this.projection();
    if (!projection) {
      return null;
    }

    const current = this.currentProjection();
    if (current && current.mes === projection.mes && current.ano === projection.ano) {
      return this.currentFgtsBalance();
    }

    return (
      this.fgtsProjection().find(
        (month) => month.mes === projection.mes && month.ano === projection.ano,
      )?.valorFGTS ?? null
    );
  });
  protected readonly projectedAssetsTotal = computed(() => {
    const savings = this.totals()?.valorPoupancaAtual;
    const fgts = this.selectedFgtsValue();
    return savings === undefined || fgts === null ? null : savings + fgts;
  });

  protected formatCurrency = formatCurrency;
  protected periodLabel = periodLabel;

  protected changePeriod(index: number): void {
    this.periodChange.emit(index);
  }

  protected chartBar(value: number | undefined): number {
    return Math.max(4, ((value ?? 0) / this.maximum()) * 100);
  }

  protected rowGroup(entry: FinanceEntry): string {
    return rowGroup(entry, this.groups());
  }

  protected rowAccount(entry: FinanceEntry): string {
    return rowAccount(entry);
  }

  protected isInstallment(entry: FinanceEntry): boolean {
    return isInstallment(entry, this.expenses(), this.projection());
  }

  protected installmentLabel(entry: FinanceEntry): string {
    return installmentLabel(entry);
  }

  protected rowStatus(entry: FinanceEntry): string {
    return rowStatus(entry, financeSections.planejamento, this.projection());
  }

  protected statusMarker(entry: FinanceEntry): 'paid' | 'pending' | 'unlaunched' {
    const status = this.rowStatus(entry);
    if (status === 'Pago' || status === 'Recebido') {
      return 'paid';
    }

    return status === 'Pendente' ? 'pending' : 'unlaunched';
  }

  protected openDetails(entry: FinanceEntry): void {
    this.entrySelected.emit(entry);
  }

}
