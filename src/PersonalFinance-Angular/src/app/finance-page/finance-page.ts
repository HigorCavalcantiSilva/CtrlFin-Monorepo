import {
  ChangeDetectionStrategy,
  Component,
  computed,
  DestroyRef,
  inject,
  OnInit,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { ConfirmationService, MessageService } from 'primeng/api';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { InputNumberModule } from 'primeng/inputnumber';
import { ToastModule } from 'primeng/toast';
import { forkJoin } from 'rxjs';
import {
  FinanceConfiguration,
  FinanceEntry,
  FinanceGroup,
  FgtsProjection,
  MonthlyProjection,
} from '../models/finance.models';
import { FinanceIcon } from '../shared/finance-icon';
import { FinanceApi } from '../services/finance-api';
import { FinanceEntryDialog, FinanceFormSubmission } from './finance-entry-dialog';
import { FinancePlanningDashboard } from './finance-planning-dashboard';
import { FinanceRecordDetails } from './finance-record-details';
import { FinanceRecordList } from './finance-record-list';
import { FinanceSettingsPanel } from './finance-settings-panel';
import { FinanceRow, FinanceSection, SectionKey, financeSections } from './finance-page.types';
import { parseFinanceError } from './finance-page.utils';
import {
  isFinanceEntry,
  isIncomeEntry,
  isInstallment,
  isRecurringTemplate,
} from './finance-record.utils';

@Component({
  selector: 'app-finance-page',
  imports: [
    ConfirmDialogModule,
    FinanceEntryDialog,
    FinanceIcon,
    FinancePlanningDashboard,
    FinanceRecordDetails,
    FinanceRecordList,
    FinanceSettingsPanel,
    FormsModule,
    InputNumberModule,
    ToastModule,
  ],
  providers: [ConfirmationService, MessageService],
  templateUrl: './finance-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FinancePage implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly api = inject(FinanceApi);
  private readonly confirmation = inject(ConfirmationService);
  private readonly messages = inject(MessageService);

  protected readonly section = signal<FinanceSection>(financeSections.planejamento);
  protected readonly loading = signal(false);
  protected readonly saving = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly rows = signal<FinanceRow[]>([]);
  protected readonly groups = signal<FinanceGroup[]>([]);
  protected readonly dialogVisible = signal(false);
  protected readonly editingRow = signal<FinanceRow | null>(null);
  protected readonly selectedDetail = signal<FinanceRow | null>(null);
  protected readonly statusSaving = signal(false);
  protected readonly occurrenceValueSaving = signal(false);
  protected readonly settingsConfigured = signal(false);
  protected readonly settingsReady = signal(false);
  protected readonly settingsConfiguration = signal<FinanceConfiguration | null>(null);
  protected readonly currentProjection = signal<MonthlyProjection | null>(null);
  protected readonly futureProjections = signal<MonthlyProjection[]>([]);
  protected readonly fgtsProjection = signal<FgtsProjection[]>([]);
  protected readonly currentFgtsBalance = signal<number | null>(null);
  protected readonly fgtsError = signal<string | null>(null);
  protected readonly selectedPeriod = signal(-1);
  protected monthsAhead = 6;

  protected readonly selectedProjection = computed(() => {
    const period = this.selectedPeriod();
    return period < 0
      ? this.currentProjection()
      : (this.futureProjections()[period] ?? null);
  });

  protected readonly icons = {
    exclamationTriangle: 'exclamation-triangle',
    plus: 'plus',
    refresh: 'refresh',
  } as const;

  ngOnInit(): void {
    this.route.data.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((data) => {
      const key = data['section'] as SectionKey;
      this.section.set(financeSections[key] ?? financeSections.planejamento);
      this.selectedPeriod.set(-1);
      this.loadSection();
    });
  }

  protected refresh(): void {
    this.loadSection();
  }

  protected loadPlanning(): void {
    this.loadPlanningData(false);
  }

  protected changePeriod(index: number): void {
    this.selectedPeriod.set(index);
  }

  protected openCreate(): void {
    this.editingRow.set(null);
    this.dialogVisible.set(true);
  }

  protected openEdit(row: FinanceRow): void {
    this.editingRow.set(row);
    this.dialogVisible.set(true);
  }

  protected editDetailEntry(row: FinanceEntry): void {
    this.closeDetails();
    this.openEdit(row);
  }

  protected openDetails(row: FinanceRow): void {
    this.selectedDetail.set(row);
  }

  protected closeDetails(): void {
    this.selectedDetail.set(null);
  }

  protected saveEntry(submission: FinanceFormSubmission): void {
    if (submission.kind === 'group') {
      const body = {
        nome: submission.nome,
        ...(submission.id === null ? {} : { id: submission.id }),
      };

      this.saving.set(true);
      this.api
        .saveGroup(body, submission.id)
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: () => {
            this.dialogVisible.set(false);
            this.messages.add({
              severity: 'success',
              summary: 'Grupo salvo',
              detail: 'As alterações foram salvas.',
            });
            this.loadGroups();
          },
          error: (error: unknown) => this.showSaveError(error),
          complete: () => this.saving.set(false),
        });
      return;
    }

    this.saving.set(true);
    this.api
      .saveEntry(submission.controller, submission.body, submission.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.dialogVisible.set(false);
          this.messages.add({
            severity: 'success',
            summary: submission.id === null ? 'Lançamento criado' : 'Lançamento atualizado',
            detail: 'As alterações foram salvas.',
          });
          this.loadEntries();
        },
        error: (error: unknown) => this.showSaveError(error),
        complete: () => this.saving.set(false),
      });
  }

  protected saveSettings(configuration: FinanceConfiguration): void {
    this.saving.set(true);
    this.api
      .saveConfiguration(configuration)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (saved) => {
          this.settingsConfigured.set(true);
          this.settingsConfiguration.set(saved);
          this.messages.add({
            severity: 'success',
            summary: 'Configurações salvas',
            detail: `Atualizadas em ${new Date(saved.dataUltimaAtualizacaoValores).toLocaleDateString('pt-BR')}.`,
          });
        },
        error: (error: unknown) => this.showSaveError(error),
        complete: () => this.saving.set(false),
      });
  }

  protected deleteRow(row: FinanceRow): void {
    const page = this.section();
    const deletesInstallmentGroup =
      page.key === 'gastos' &&
      isFinanceEntry(row) &&
      row.gastoParcelaInicialId == null &&
      isInstallment(row, this.rows(), null);
    this.confirmation.confirm({
      header: 'Confirmar exclusão',
      message: deletesInstallmentGroup
        ? `Deseja excluir o parcelamento “${this.rowName(row)}” e todas as suas parcelas? Esta ação não pode ser desfeita.`
        : `Deseja excluir “${this.rowName(row)}”? Esta ação não pode ser desfeita.`,
      acceptLabel: 'Excluir',
      rejectLabel: 'Cancelar',
      acceptButtonStyleClass: 'p-button-danger',
      accept: () => {
        this.api
          .delete(page.kind === 'groups' ? 'Grupo' : (page.controller ?? ''), row.id)
          .pipe(takeUntilDestroyed(this.destroyRef))
          .subscribe({
            next: () => {
              this.closeDetails();
              this.messages.add({ severity: 'success', summary: 'Registro excluído' });
              this.loadSection();
            },
            error: (error: unknown) => this.showSaveError(error),
          });
      },
    });
  }

  protected changeDetailStatus(row: FinanceEntry): void {
    if (this.statusSaving()) {
      return;
    }

    const isIncome = isIncomeEntry(row, this.section(), this.selectedProjection());
    let request:
      | ReturnType<FinanceApi['registerRecurringOccurrence']>
      | ReturnType<FinanceApi['saveEntry']>;

    if (isRecurringTemplate(row, this.section(), this.selectedProjection())) {
      const month = this.selectedProjection();
      if (!month || this.section().kind !== 'planning') {
        return;
      }

      request = this.api.registerRecurringOccurrence(
        isIncome ? 'GanhoRecorrente' : 'GastoRecorrente',
        row.id,
        month.mes,
        month.ano,
      );
    } else {
      if (!row.mesAno) {
        this.messages.add({
          severity: 'error',
          summary: 'Não foi possível atualizar o status',
          detail: 'Este lançamento não possui um mês informado.',
        });
        return;
      }

      request = this.api.saveEntry(
        isIncome ? 'Ganho' : 'Gasto',
        {
          id: row.id,
          grupoId: row.grupoId,
          descricao: row.descricao,
          valor: row.valor,
          recebido: !row.recebido,
          mesAno: row.mesAno,
          contaMovimentada: row.contaMovimentada,
        },
        row.id,
      );
    }

    this.statusSaving.set(true);
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (updated) => {
        this.selectedDetail.set(updated);
        this.messages.add({
          severity: 'success',
          summary: isIncome ? 'Recebimento atualizado' : 'Pagamento atualizado',
        });
        if (this.section().kind === 'planning') {
          this.loadPlanningData(true);
        } else {
          this.loadEntries();
        }
      },
      error: (error: unknown) => {
        this.statusSaving.set(false);
        this.showSaveError(error);
      },
      complete: () => this.statusSaving.set(false),
    });
  }

  protected saveRecurringValue(change: { entry: FinanceEntry; value: number }): void {
    const projection = this.selectedProjection();
    if (!projection || this.section().kind !== 'planning' || this.occurrenceValueSaving()) {
      return;
    }

    const isIncome = isIncomeEntry(change.entry, this.section(), projection);
    const isTemplate = isRecurringTemplate(change.entry, this.section(), projection);
    const request = isTemplate
      ? this.api.updateRecurringOccurrenceValue(
          isIncome ? 'GanhoRecorrente' : 'GastoRecorrente',
          change.entry.id,
          projection.mes,
          projection.ano,
          change.value,
        )
      : this.api.saveEntry(
          isIncome ? 'Ganho' : 'Gasto',
          {
            id: change.entry.id,
            grupoId: change.entry.grupoId,
            descricao: change.entry.descricao,
            valor: change.value,
            recebido: change.entry.recebido ?? false,
            mesAno: change.entry.mesAno,
            contaMovimentada: change.entry.contaMovimentada,
          },
          change.entry.id,
        );

    this.occurrenceValueSaving.set(true);
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.closeDetails();
        this.messages.add({
          severity: 'success',
          summary: 'Valor do mês atualizado',
          detail: 'A recorrência original foi mantida.',
        });
        this.loadPlanningData(true);
      },
      error: (error: unknown) => {
        this.occurrenceValueSaving.set(false);
        this.showSaveError(error);
      },
      complete: () => this.occurrenceValueSaving.set(false),
    });
  }

  private loadSection(): void {
    const page = this.section();
    this.error.set(null);
    this.rows.set([]);

    if (page.kind === 'planning') {
      this.loadPlanningData(false);
    } else if (page.kind === 'entries') {
      this.loadEntries();
    } else if (page.kind === 'groups') {
      this.loadGroups();
    } else {
      this.loadSettings();
    }
  }

  private loadPlanningData(preserveSelectedPeriod: boolean): void {
    const selectedPeriod = preserveSelectedPeriod ? this.selectedPeriod() : -1;
    const months = Math.min(24, Math.max(1, Number(this.monthsAhead) || 1));
    this.error.set(null);
    this.fgtsError.set(null);
    this.currentFgtsBalance.set(null);
    this.loading.set(true);

    this.api
      .getPlanningDashboard(months)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (dashboard) => {
          this.currentProjection.set(dashboard.mesAtual);
          this.futureProjections.set(dashboard.mesesPosteriores);
          this.fgtsProjection.set(dashboard.fgtsMesesPosteriores);
          this.currentFgtsBalance.set(dashboard.saldoFgtsAtual);
          this.fgtsError.set(dashboard.erroFgts);
          this.groups.set(dashboard.grupos);
          this.selectedPeriod.set(selectedPeriod);
          this.loading.set(false);
        },
        error: (error: unknown) => {
          this.loading.set(false);
          this.error.set(parseFinanceError(error));
        },
      });
  }

  private loadEntries(): void {
    const controller = this.section().controller;
    if (!controller) {
      return;
    }

    this.loading.set(true);
    forkJoin({
      entries: this.api.listEntries(controller),
      groups: this.api.listGroups(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ entries, groups }) => {
          this.rows.set(entries);
          this.groups.set(groups);
          this.loading.set(false);
        },
        error: (error: unknown) => {
          this.error.set(parseFinanceError(error));
          this.loading.set(false);
        },
      });
  }

  private loadGroups(): void {
    this.loading.set(true);
    this.api
      .listGroups()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (groups) => {
          this.groups.set(groups);
          this.rows.set(groups);
          this.loading.set(false);
        },
        error: (error: unknown) => {
          this.error.set(parseFinanceError(error));
          this.loading.set(false);
        },
      });
  }

  private loadSettings(): void {
    this.loading.set(true);
    this.settingsReady.set(false);
    this.settingsConfigured.set(false);
    this.api
      .getConfiguration()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (configuration) => {
          this.settingsReady.set(true);
          this.settingsConfigured.set(true);
          this.settingsConfiguration.set(configuration);
          this.loading.set(false);
        },
        error: (error: unknown) => {
          const message = parseFinanceError(error);
          if (message.includes('Configuração não cadastrada')) {
            this.settingsReady.set(true);
            this.settingsConfigured.set(false);
            this.settingsConfiguration.set({
              id: 0,
              poupancaValorAtual: 0,
              fgtsValorAtual: 0,
              fgtsPorcentagemJurosMensal: 0,
              fgtsPorcentagemSalario: 0,
              dataUltimaAtualizacaoValores: new Date().toISOString(),
            });
          } else {
            this.error.set(message);
          }
          this.loading.set(false);
        },
      });
  }

  private rowName(row: FinanceRow): string {
    return 'nome' in row ? row.nome : row.descricao;
  }

  private showSaveError(error: unknown): void {
    this.saving.set(false);
    this.messages.add({
      severity: 'error',
      summary: 'Não foi possível salvar',
      detail: parseFinanceError(error),
    });
  }
}
