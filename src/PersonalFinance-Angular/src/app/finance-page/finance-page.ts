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
import {
  AbstractControl,
  FormControl,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ConfirmationService, MessageService } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { DatePickerModule } from 'primeng/datepicker';
import { DialogModule } from 'primeng/dialog';
import { InputNumberModule } from 'primeng/inputnumber';
import { InputTextModule } from 'primeng/inputtext';
import { SelectModule } from 'primeng/select';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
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

type SectionKey =
  | 'planejamento'
  | 'ganhos'
  | 'ganhos-recorrentes'
  | 'gastos'
  | 'gastos-recorrentes'
  | 'configuracoes'
  | 'grupos';

type SectionKind = 'planning' | 'entries' | 'settings' | 'groups';

interface SectionDefinition {
  key: SectionKey;
  title: string;
  description: string;
  kind: SectionKind;
  controller?: string;
  recurring?: boolean;
  income?: boolean;
}

type FinanceRow = FinanceEntry | FinanceGroup;

const sections: Record<SectionKey, SectionDefinition> = {
  planejamento: {
    key: 'planejamento',
    title: 'Planejamento financeiro',
    description: 'Acompanhe o mês atual e visualize o que vem pela frente.',
    kind: 'planning',
  },
  ganhos: {
    key: 'ganhos',
    title: 'Ganhos',
    description: 'Registre entradas pontuais e acompanhe o que já recebeu.',
    kind: 'entries',
    controller: 'Ganho',
    income: true,
  },
  'ganhos-recorrentes': {
    key: 'ganhos-recorrentes',
    title: 'Ganhos recorrentes',
    description: 'Organize salários e outras entradas que se repetem.',
    kind: 'entries',
    controller: 'GanhoRecorrente',
    recurring: true,
    income: true,
  },
  gastos: {
    key: 'gastos',
    title: 'Gastos',
    description: 'Acompanhe despesas, pagamentos e parcelamentos.',
    kind: 'entries',
    controller: 'Gasto',
  },
  'gastos-recorrentes': {
    key: 'gastos-recorrentes',
    title: 'Gastos recorrentes',
    description: 'Tenha as contas fixas sempre presentes no seu planejamento.',
    kind: 'entries',
    controller: 'GastoRecorrente',
    recurring: true,
  },
  configuracoes: {
    key: 'configuracoes',
    title: 'Configurações',
    description: 'Defina seus saldos atuais e os parâmetros de projeção.',
    kind: 'settings',
  },
  grupos: {
    key: 'grupos',
    title: 'Grupos',
    description: 'Separe seus lançamentos por categorias que fazem sentido para você.',
    kind: 'groups',
  },
};

function parseError(error: unknown): string {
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

function dateValue(value: string | null | undefined): Date | null {
  if (!value) {
    return null;
  }

  const parsed = new Date(value);
  return Number.isNaN(parsed.getTime()) ? null : parsed;
}

function toApiDate(value: Date | null): string | null {
  if (!value) {
    return null;
  }

  const month = String(value.getMonth() + 1).padStart(2, '0');
  const day = String(value.getDate()).padStart(2, '0');
  return `${value.getFullYear()}-${month}-${day}T00:00:00`;
}

const nonBlank: ValidatorFn = (control: AbstractControl): ValidationErrors | null =>
  typeof control.value === 'string' && control.value.trim().length === 0
    ? { required: true }
    : null;

@Component({
  selector: 'app-finance-page',
  imports: [
    ButtonModule,
    ConfirmDialogModule,
    DatePickerModule,
    DialogModule,
    FormsModule,
    InputNumberModule,
    InputTextModule,
    FinanceIcon,
    ReactiveFormsModule,
    RouterLink,
    SelectModule,
    TableModule,
    TagModule,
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

  protected readonly section = signal<SectionDefinition>(sections.planejamento);
  protected readonly loading = signal(false);
  protected readonly saving = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly rows = signal<FinanceRow[]>([]);
  protected readonly groups = signal<FinanceGroup[]>([]);
  protected readonly searchTerm = signal('');
  protected readonly dialogVisible = signal(false);
  protected readonly calendarOpen = signal(false);
  protected readonly detailsVisible = signal(false);
  protected readonly selectedDetail = signal<FinanceRow | null>(null);
  protected readonly statusSaving = signal(false);
  protected readonly editing = signal(false);
  protected readonly settingsConfigured = signal(false);
  protected readonly settingsReady = signal(false);
  protected readonly configurationId = signal(0);
  protected readonly currentProjection = signal<MonthlyProjection | null>(null);
  protected readonly futureProjections = signal<MonthlyProjection[]>([]);
  protected readonly fgtsProjection = signal<FgtsProjection[]>([]);
  protected readonly currentFgtsBalance = signal<number | null>(null);
  protected readonly fgtsError = signal<string | null>(null);
  protected readonly selectedPeriod = signal(-1);
  protected monthsAhead = 6;

  protected readonly visibleRows = computed(() => {
    const term = this.searchTerm().trim().toLocaleLowerCase('pt-BR');
    const rows = this.rows().filter((row) => {
      if (!term) {
        return true;
      }
      const label = 'nome' in row ? row.nome : row.descricao;
      return label.toLocaleLowerCase('pt-BR').includes(term);
    });

    if (this.section().key !== 'gastos') {
      return rows;
    }

    return [...rows].sort((left, right) => {
      if (!('grupoId' in left) || !('grupoId' in right)) {
        return 0;
      }

      const leftRootId = left.gastoParcelaInicialId ?? left.id;
      const rightRootId = right.gastoParcelaInicialId ?? right.id;
      if (leftRootId !== rightRootId) {
        return leftRootId - rightRootId;
      }

      const leftInstallment = left.atualParcela ?? (left.gastoParcelaInicialId == null ? 1 : left.id);
      const rightInstallment = right.atualParcela ?? (right.gastoParcelaInicialId == null ? 1 : right.id);
      return leftInstallment - rightInstallment;
    });
  });

  protected readonly selectedProjection = computed(() => {
    const period = this.selectedPeriod();
    return period < 0 ? this.currentProjection() : (this.futureProjections()[period] ?? null);
  });

  protected readonly projectionMonths = computed(() => {
    const current = this.currentProjection();
    return current ? [current, ...this.futureProjections()] : this.futureProjections();
  });

  protected readonly settingsForm = new FormGroup({
    poupancaValorAtual: new FormControl<number | null>(0, [Validators.required, Validators.min(0)]),
    fgtsValorAtual: new FormControl<number | null>(0, [Validators.required, Validators.min(0)]),
    fgtsJurosPercentual: new FormControl<number | null>(0, [
      Validators.required,
      Validators.min(0),
    ]),
    fgtsSalarioPercentual: new FormControl<number | null>(0, [
      Validators.required,
      Validators.min(0),
    ]),
  });

  protected readonly entryForm = new FormGroup({
    descricao: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, nonBlank],
    }),
    nome: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, nonBlank],
    }),
    grupoId: new FormControl<number | null>(null, Validators.required),
    valor: new FormControl<number | null>(null, [
      Validators.required,
      Validators.min(0.01),
    ]),
    recebido: new FormControl(false, { nonNullable: true }),
    mesAno: new FormControl<Date | null>(new Date(), Validators.required),
    inicioMesAno: new FormControl<Date | null>(new Date()),
    fimMesAno: new FormControl<Date | null>(null),
    contaMovimentada: new FormControl(0, { nonNullable: true }),
    quantidadeParcelas: new FormControl(1, {
      nonNullable: true,
      validators: [Validators.min(1)],
    }),
  });

  protected readonly accountOptions = [
    { label: 'Conta corrente', value: 0 },
    { label: 'Poupança', value: 1 },
    { label: 'FGTS', value: 2 },
  ];

  protected readonly icons = {
    arrowDownLeft: 'arrow-down-left',
    arrowUpRight: 'arrow-up-right',
    buildingColumns: 'building-columns',
    calendar: 'calendar',
    chartLine: 'chart-line',
    chartPie: 'chart-pie',
    dollar: 'dollar',
    exclamationTriangle: 'exclamation-triangle',
    folder: 'folder',
    inbox: 'inbox',
    infoCircle: 'info-circle',
    pencil: 'pencil',
    plus: 'plus',
    refresh: 'refresh',
    search: 'search',
    trash: 'trash',
    wallet: 'wallet',
  } as const;

  protected readonly groupOptions = computed(() =>
    this.groups().map((group) => ({ label: group.nome, value: group.id })),
  );

  protected readonly projectionMaximum = computed(() =>
    Math.max(
      1,
      ...this.projectionMonths().flatMap((month) => [
        month.totaisMes?.valorTotalGanho ?? 0,
        month.totaisMes?.valorTotalGasto ?? 0,
      ]),
    ),
  );

  ngOnInit(): void {
    this.route.data.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((data) => {
      const key = data['section'] as SectionKey;
      this.section.set(sections[key] ?? sections.planejamento);
      this.selectedPeriod.set(-1);
      this.loadSection();
    });
  }

  protected refresh(): void {
    this.loadSection();
  }

  protected updateSearchTerm(event: Event): void {
    if (event.target instanceof HTMLInputElement) {
      this.searchTerm.set(event.target.value);
    }
  }

  protected rowName(row: FinanceRow): string {
    return 'nome' in row ? row.nome : row.descricao;
  }

  protected rowGroup(row: FinanceRow): string {
    return 'grupoId' in row ? this.groups().find((group) => group.id === row.grupoId)?.nome ?? '—' : '—';
  }

  protected rowValue(row: FinanceRow): number | null {
    return 'valor' in row ? row.valor : null;
  }

  protected isInstallment(row: FinanceRow): boolean {
    return 'grupoId' in row &&
      ((row.totalParcelas ?? row.quantidadeParcelas ?? 1) > 1 ||
        row.gastoParcelaInicialId != null ||
        this.rows().some((candidate) => 'grupoId' in candidate && candidate.gastoParcelaInicialId === row.id) ||
        this.projectionExpenses.some((candidate) => candidate.gastoParcelaInicialId === row.id));
  }

  protected installmentLabel(row: FinanceRow): string {
    if (!('grupoId' in row)) {
      return '';
    }

    const current = row.atualParcela ?? (row.gastoParcelaInicialId == null ? 1 : null);
    const total = row.totalParcelas ?? row.quantidadeParcelas;
    return current !== null && total ? `Parcela ${current}/${total}` : 'Parcelada';
  }

  protected rowPeriod(row: FinanceRow): string {
    if (!('grupoId' in row)) {
      return '—';
    }

    if (this.section().recurring) {
      const start = dateValue(row.inicioMesAno);
      const end = dateValue(row.fimMesAno);
      if (start && end) {
        return `${this.formatMonth(start)} até ${this.formatMonth(end)}`;
      }
      if (start) {
        return `A partir de ${this.formatMonth(start)}`;
      }
      return 'Sem data definida';
    }

    const date = dateValue(row.mesAno);
    return date ? this.formatMonth(date) : '—';
  }

  protected rowAccount(row: FinanceRow): string {
    if (!('contaMovimentada' in row)) {
      return '—';
    }

    return this.accountOptions.find((option) => option.value === row.contaMovimentada)?.label ?? '—';
  }

  protected rowStatus(row: FinanceRow): string {
    if (!('recebido' in row)) {
      return this.isRecurringTemplate(row) && this.section().kind === 'planning'
        ? 'Não lançado'
        : 'Recorrente';
    }

    if (this.isRecurringTemplate(row)) {
      return 'Recorrente';
    }

    if (!row.recebido) {
      return 'Pendente';
    }

    return this.isIncomeEntry(row) ? 'Recebido' : 'Pago';
  }

  protected statusMarker(row: FinanceRow): 'paid' | 'pending' | 'unlaunched' {
    const status = this.rowStatus(row);
    if (status === 'Pago' || status === 'Recebido') {
      return 'paid';
    }

    return status === 'Pendente' ? 'pending' : 'unlaunched';
  }

  protected rowStatusSeverity(row: FinanceRow): 'success' | 'warn' | 'info' {
    if (!('recebido' in row) || this.isRecurringTemplate(row)) {
      return 'info';
    }

    return row.recebido ? 'success' : 'warn';
  }

  protected isGroupRow(row: FinanceRow): row is FinanceGroup {
    return 'nome' in row;
  }

  protected isRecurringEntry(row: FinanceRow): boolean {
    if (!('grupoId' in row)) {
      return false;
    }

    return this.isRecurringTemplate(row) ||
      row.ganhoRecorrenteId != null ||
      row.gastoRecorrenteId != null;
  }

  protected isRecurringTemplate(row: FinanceRow): boolean {
    if (!('grupoId' in row)) {
      return false;
    }

    if (this.section().recurring) {
      return true;
    }

    const projection = this.selectedProjection();
    return projection !== null &&
      ([...projection.ganhosRecorrentes, ...projection.gastosRecorrentes].includes(row));
  }

  protected isIncomeEntry(row: FinanceRow): boolean {
    if (!('grupoId' in row)) {
      return false;
    }

    if (this.section().income !== undefined) {
      return this.section().income === true;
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

    const projection = this.selectedProjection();
    if (!projection) {
      return false;
    }

    return [...projection.ganhos, ...projection.ganhosRecorrentes].some((entry) =>
      entry.id === row.id && entry.grupoId === row.grupoId && entry.descricao === row.descricao,
    );
  }

  protected detailPeriod(row: FinanceRow): string {
    if (!('grupoId' in row)) {
      return '—';
    }

    if (this.isRecurringTemplate(row)) {
      const start = dateValue(row.inicioMesAno);
      const end = dateValue(row.fimMesAno);
      if (start && end) {
        return `${this.formatMonth(start)} até ${this.formatMonth(end)}`;
      }
      if (start) {
        return `A partir de ${this.formatMonth(start)}`;
      }
      return 'Sem data definida';
    }

    const date = dateValue(row.mesAno);
    return date ? this.formatMonth(date) : '—';
  }

  protected detailDialogTitle(): string {
    const detail = this.selectedDetail();
    return detail ? `Detalhes: ${this.rowName(detail)}` : 'Detalhes do registro';
  }

  protected openDetails(row: FinanceRow): void {
    this.selectedDetail.set(row);
    this.detailsVisible.set(true);
  }

  protected closeDetails(): void {
    this.detailsVisible.set(false);
  }

  protected canChangeStatus(row: FinanceRow): boolean {
    if (!('grupoId' in row)) {
      return false;
    }

    return !this.isRecurringTemplate(row) || this.section().kind === 'planning';
  }

  protected statusActionLabel(row: FinanceRow): string {
    if (!('grupoId' in row)) {
      return '';
    }

    const action = this.isIncomeEntry(row) ? 'recebimento' : 'pagamento';
    if (this.isRecurringTemplate(row)) {
      return `Marcar como ${this.isIncomeEntry(row) ? 'recebido' : 'pago'}`;
    }

    return row.recebido
      ? `Desfazer ${action}`
      : `Marcar como ${this.isIncomeEntry(row) ? 'recebido' : 'pago'}`;
  }

  protected changeDetailStatus(row: FinanceRow): void {
    if (!('grupoId' in row) || this.statusSaving()) {
      return;
    }

    const isIncome = this.isIncomeEntry(row);
    let request: ReturnType<FinanceApi['registerRecurringOccurrence']> | ReturnType<FinanceApi['saveEntry']>;
    if (this.isRecurringTemplate(row)) {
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

      const nextStatus = !row.recebido;
      request = this.api.saveEntry(
        isIncome ? 'Ganho' : 'Gasto',
        {
          id: row.id,
          grupoId: row.grupoId,
          descricao: row.descricao,
          valor: row.valor,
          recebido: nextStatus,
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
          this.loadPlanning(true);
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

  protected openCreate(): void {
    this.calendarOpen.set(false);
    this.editing.set(false);
    this.editingEntryId = null;
    this.editingGroupId = null;
    this.entryForm.reset({
      descricao: '',
      nome: '',
      grupoId: null,
      valor: null,
      recebido: false,
      mesAno: new Date(),
      inicioMesAno: new Date(),
      fimMesAno: null,
      contaMovimentada: 0,
      quantidadeParcelas: 1,
    });
    this.dialogVisible.set(true);
  }

  protected onEntryDialogVisibilityChange(visible: boolean): void {
    this.dialogVisible.set(visible);
    if (!visible) {
      this.calendarOpen.set(false);
    }
  }

  protected openEdit(row: FinanceRow): void {
    this.calendarOpen.set(false);
    this.editing.set(true);
    if ('nome' in row) {
      this.editingGroupId = row.id;
      this.editingEntryId = null;
      this.entryForm.patchValue({ nome: row.nome });
    } else {
      this.editingEntryId = row.id;
      this.editingGroupId = null;
      this.entryForm.patchValue({
        descricao: row.descricao,
        grupoId: row.grupoId,
        valor: row.valor,
        recebido: row.recebido,
        mesAno: dateValue(row.mesAno),
        inicioMesAno: dateValue(row.inicioMesAno),
        fimMesAno: dateValue(row.fimMesAno),
        contaMovimentada: row.contaMovimentada,
        quantidadeParcelas: row.quantidadeParcelas ?? 1,
      });
    }
    this.entryForm.markAsPristine();
    this.dialogVisible.set(true);
  }

  protected saveEntry(): void {
    const page = this.section();
    if (page.kind === 'groups') {
      const name = this.entryForm.controls.nome.value.trim();
      this.entryForm.controls.nome.markAsTouched();
      if (this.entryForm.controls.nome.invalid || !name) {
        return;
      }

      const editingId = this.editing() ? this.editingGroupId : null;
      this.saving.set(true);
      this.api.saveGroup({ nome: name, ...(editingId === null ? {} : { id: editingId }) }, editingId)
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: () => {
            this.onEntryDialogVisibilityChange(false);
            this.messages.add({ severity: 'success', summary: 'Grupo salvo', detail: 'As alterações foram salvas.' });
            this.loadGroups();
          },
          error: (error: unknown) => this.showSaveError(error),
          complete: () => this.saving.set(false),
        });
      return;
    }

    const form = this.entryForm.getRawValue();
    if (
      !form.descricao.trim() ||
      form.grupoId === null ||
      form.valor === null ||
      form.valor <= 0 ||
      (!page.recurring && form.mesAno === null) ||
      (!page.recurring && !page.income && this.entryForm.controls.quantidadeParcelas.invalid)
    ) {
      this.entryForm.markAllAsTouched();
      return;
    }

    const editingId = this.editing() ? this.editingEntryId : null;
    const body: Record<string, unknown> = {
      grupoId: form.grupoId,
      descricao: form.descricao.trim(),
      valor: form.valor,
      contaMovimentada: form.contaMovimentada,
    };

    if (!page.recurring) {
      body['recebido'] = form.recebido;
    }

    if (editingId !== null) {
      body['id'] = editingId;
    }
    if (page.recurring) {
      body['inicioMesAno'] = toApiDate(form.inicioMesAno);
      body['fimMesAno'] = toApiDate(form.fimMesAno);
    } else {
      body['mesAno'] = toApiDate(form.mesAno);
      if (!page.income) {
        body['quantidadeParcelas'] = form.quantidadeParcelas;
      }
    }

    this.saving.set(true);
    this.api.saveEntry(page.controller ?? '', body, editingId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.onEntryDialogVisibilityChange(false);
          this.messages.add({
            severity: 'success',
            summary: editingId === null ? 'Lançamento criado' : 'Lançamento atualizado',
            detail: 'As alterações foram salvas.',
          });
          this.loadEntries();
        },
        error: (error: unknown) => this.showSaveError(error),
        complete: () => this.saving.set(false),
      });
  }

  protected deleteRow(row: FinanceRow): void {
    const page = this.section();
    this.confirmation.confirm({
      header: 'Confirmar exclusão',
      message: `Deseja excluir “${this.rowName(row)}”? Esta ação não pode ser desfeita.`,
      acceptLabel: 'Excluir',
      rejectLabel: 'Cancelar',
      acceptButtonStyleClass: 'p-button-danger',
      accept: () => {
        this.api
          .delete(page.kind === 'groups' ? 'Grupo' : (page.controller ?? ''), row.id)
          .pipe(takeUntilDestroyed(this.destroyRef))
          .subscribe({
            next: () => {
              this.messages.add({ severity: 'success', summary: 'Registro excluído' });
              this.loadSection();
            },
            error: (error: unknown) => this.showSaveError(error),
          });
      },
    });
  }

  protected formatCurrency(value: number | null | undefined): string {
    return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(value ?? 0);
  }

  protected validationMessage(control: AbstractControl, field: string): string | null {
    if (!control.touched || !control.invalid) {
      return null;
    }

    if (control.hasError('required')) {
      return `Informe ${field}.`;
    }

    const minimum = control.getError('min')?.min;
    if (typeof minimum === 'number') {
      return `O mínimo para ${field} é ${minimum}.`;
    }

    return `Confira o campo ${field}.`;
  }

  protected periodLabel(month: Pick<MonthlyProjection, 'mes' | 'ano'>): string {
    return new Intl.DateTimeFormat('pt-BR', { month: 'short' })
      .format(new Date(month.ano, month.mes - 1, 1))
      .replace('.', '');
  }

  protected chartBar(value: number | undefined): number {
    return Math.max(4, ((value ?? 0) / this.projectionMaximum()) * 100);
  }

  protected changePeriod(index: number): void {
    this.selectedPeriod.set(index);
  }

  protected loadPlanning(preserveSelectedPeriod = false): void {
    const selectedPeriod = preserveSelectedPeriod ? this.selectedPeriod() : -1;
    const months = Math.min(24, Math.max(1, Number(this.monthsAhead) || 1));
    this.error.set(null);
    this.fgtsError.set(null);
    this.currentFgtsBalance.set(null);
    this.loading.set(true);

    forkJoin({
      current: this.api.getCurrentProjection(),
      future: this.api.getFutureProjections(months),
      groups: this.api.listGroups(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ current, future, groups }) => {
          this.currentProjection.set(current);
          this.futureProjections.set(future);
          this.groups.set(groups);
          this.selectedPeriod.set(selectedPeriod);
          this.loading.set(false);
          this.api
            .getFutureFgts(months)
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe({
              next: (projection) => this.fgtsProjection.set(projection),
              error: (error: unknown) => this.fgtsError.set(parseError(error)),
            });
          this.api
            .getConfiguration()
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe({
              next: (configuration) => this.currentFgtsBalance.set(configuration.fgtsValorAtual),
              error: (error: unknown) => this.fgtsError.set(parseError(error)),
            });
        },
        error: (error: unknown) => {
          this.loading.set(false);
          this.error.set(parseError(error));
        },
      });
  }

  protected saveSettings(): void {
    if (!this.settingsReady() || this.settingsForm.invalid) {
      this.settingsForm.markAllAsTouched();
      return;
    }

    const value = this.settingsForm.getRawValue();
    const configuration: FinanceConfiguration = {
      id: this.configurationId(),
      poupancaValorAtual: value.poupancaValorAtual ?? 0,
      fgtsValorAtual: value.fgtsValorAtual ?? 0,
      fgtsPorcentagemJurosMensal: (value.fgtsJurosPercentual ?? 0) / 100,
      fgtsPorcentagemSalario: value.fgtsSalarioPercentual ?? 0,
      dataUltimaAtualizacaoValores: new Date().toISOString(),
    };

    this.saving.set(true);
    this.api
      .saveConfiguration(configuration)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (saved) => {
          this.settingsConfigured.set(true);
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

  protected get planningTotals() {
    return this.selectedProjection()?.totaisMes ?? null;
  }

  protected get monthlySurplus(): number {
    const totals = this.planningTotals;
    return (totals?.valorTotalGanho ?? 0) - (totals?.valorTotalGasto ?? 0);
  }

  protected get projectionIncomes(): FinanceEntry[] {
    const month = this.selectedProjection();
    return month ? [...month.ganhos, ...month.ganhosRecorrentes] : [];
  }

  protected get projectionExpenses(): FinanceEntry[] {
    const month = this.selectedProjection();
    return month ? [...month.gastos, ...month.gastosRecorrentes] : [];
  }

  protected get selectedFgtsValue(): number | null {
    const projection = this.selectedProjection();
    if (!projection) {
      return null;
    }

    const current = this.currentProjection();
    if (current && current.mes === projection.mes && current.ano === projection.ano) {
      return this.currentFgtsBalance();
    }

    return this.fgtsProjection().find((month) =>
      month.mes === projection.mes && month.ano === projection.ano,
    )?.valorFGTS ?? null;
  }

  protected get projectedAssetsTotal(): number | null {
    const savings = this.planningTotals?.valorPoupancaAtual;
    const fgts = this.selectedFgtsValue;
    return savings === undefined || fgts === null ? null : savings + fgts;
  }

  private editingEntryId: number | null = null;
  private editingGroupId: number | null = null;

  private loadSection(): void {
    const page = this.section();
    this.error.set(null);
    this.rows.set([]);

    if (page.kind === 'planning') {
      this.loadPlanning();
    } else if (page.kind === 'entries') {
      this.loadEntries();
    } else if (page.kind === 'groups') {
      this.loadGroups();
    } else {
      this.loadSettings();
    }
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
          this.error.set(parseError(error));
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
          this.error.set(parseError(error));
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
          this.patchSettings(configuration);
          this.loading.set(false);
        },
        error: (error: unknown) => {
          const message = parseError(error);
          if (message.includes('Configuração não cadastrada')) {
            this.settingsReady.set(true);
            this.settingsConfigured.set(false);
            this.patchSettings({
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

  private patchSettings(configuration: FinanceConfiguration): void {
    this.configurationId.set(configuration.id);
    this.settingsForm.patchValue({
      poupancaValorAtual: configuration.poupancaValorAtual,
      fgtsValorAtual: configuration.fgtsValorAtual,
      fgtsJurosPercentual: configuration.fgtsPorcentagemJurosMensal * 100,
      fgtsSalarioPercentual: configuration.fgtsPorcentagemSalario,
    });
  }

  private showSaveError(error: unknown): void {
    this.saving.set(false);
    const detail = parseError(error);
    this.messages.add({ severity: 'error', summary: 'Não foi possível salvar', detail });
  }

  private formatMonth(date: Date): string {
    return new Intl.DateTimeFormat('pt-BR', { month: 'short', year: 'numeric' })
      .format(date)
      .replace('.', '');
  }
}
