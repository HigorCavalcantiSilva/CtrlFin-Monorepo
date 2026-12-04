import { ChangeDetectionStrategy, Component, effect, input, output, signal } from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { DatePickerModule } from 'primeng/datepicker';
import { DialogModule } from 'primeng/dialog';
import { InputNumberModule } from 'primeng/inputnumber';
import { InputTextModule } from 'primeng/inputtext';
import { SelectModule } from 'primeng/select';
import { FinanceGroup } from '../models/finance.models';
import { FieldError } from '../shared/field-error';
import { FinanceSection, FinanceRow, financeAccounts } from './finance-page.types';
import { dateValue, toApiDate } from './finance-page.utils';

export type FinanceFormSubmission =
  | { kind: 'group'; id: number | null; nome: string }
  | { kind: 'entry'; id: number | null; controller: string; body: Record<string, unknown> };

const nonBlank: ValidatorFn = (control: AbstractControl): ValidationErrors | null =>
  typeof control.value === 'string' && control.value.trim().length === 0
    ? { required: true }
    : null;

@Component({
  selector: 'app-finance-entry-dialog',
  imports: [
    DatePickerModule,
    DialogModule,
    FieldError,
    InputNumberModule,
    InputTextModule,
    ReactiveFormsModule,
    SelectModule,
  ],
  templateUrl: './finance-entry-dialog.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FinanceEntryDialog {
  readonly section = input.required<FinanceSection>();
  readonly groups = input<FinanceGroup[]>([]);
  readonly visible = input(false);
  readonly editingRow = input<FinanceRow | null>(null);
  readonly saving = input(false);

  readonly visibleChange = output<boolean>();
  readonly submitted = output<FinanceFormSubmission>();

  protected readonly calendarOpen = signal(false);

  protected readonly form = new FormGroup({
    descricao: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, nonBlank],
    }),
    nome: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, nonBlank],
    }),
    grupoId: new FormControl<number | null>(null, Validators.required),
    valor: new FormControl<number | null>(null, [Validators.required, Validators.min(0.01)]),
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

  protected readonly accountOptions = financeAccounts;

  private previousVisible = false;
  private previousEditingRow: FinanceRow | null = null;

  constructor() {
    effect(() => {
      const visible = this.visible();
      const row = this.editingRow();
      if (visible && (!this.previousVisible || row !== this.previousEditingRow)) {
        this.resetForm(row);
      }
      this.previousVisible = visible;
      this.previousEditingRow = row;
    });
  }

  protected close(): void {
    this.calendarOpen.set(false);
    this.visibleChange.emit(false);
  }

  protected updateVisibility(visible: boolean): void {
    if (!visible) {
      this.calendarOpen.set(false);
    }
    this.visibleChange.emit(visible);
  }

  protected updateCalendarState(open: boolean): void {
    this.calendarOpen.set(open);
  }

  protected selectGroup(value: unknown): void {
    let groupId: number | null = null;
    if (typeof value === 'number' || typeof value === 'string') {
      const parsedId = Number(value);
      if (Number.isInteger(parsedId)) {
        groupId = parsedId;
      }
    } else if (value !== null && typeof value === 'object' && 'id' in value) {
      const parsedId = Number(value.id);
      if (Number.isInteger(parsedId)) {
        groupId = parsedId;
      }
    }

    const selectedGroup = this.groups().find((group) => group.id === groupId);
    this.form.controls.grupoId.setValue(selectedGroup?.id ?? null);
    this.form.controls.grupoId.markAsDirty();
    this.form.controls.grupoId.markAsTouched();
  }

  protected submit(): void {
    const section = this.section();
    const row = this.editingRow();
    const editingId = row?.id ?? null;

    if (section.kind === 'groups') {
      const name = this.form.controls.nome.value.trim();
      this.form.controls.nome.markAsTouched();
      if (this.form.controls.nome.invalid || !name) {
        return;
      }
      this.submitted.emit({ kind: 'group', id: editingId, nome: name });
      return;
    }

    const value = this.form.getRawValue();
    this.form.markAllAsTouched();
    const hasInvalidValue =
      this.form.controls.descricao.invalid ||
      this.form.controls.grupoId.invalid ||
      this.form.controls.valor.invalid ||
      (!section.recurring && this.form.controls.mesAno.invalid) ||
      (!section.recurring && !section.income && this.form.controls.quantidadeParcelas.invalid);

    if (hasInvalidValue) {
      return;
    }

    const body: Record<string, unknown> = {
      grupoId: value.grupoId,
      descricao: value.descricao.trim(),
      valor: value.valor,
      contaMovimentada: value.contaMovimentada,
    };

    if (!section.recurring) {
      body['recebido'] = value.recebido;
    }
    if (editingId !== null) {
      body['id'] = editingId;
    }
    if (section.recurring) {
      body['inicioMesAno'] = toApiDate(value.inicioMesAno);
      body['fimMesAno'] = toApiDate(value.fimMesAno);
    } else {
      body['mesAno'] = toApiDate(value.mesAno);
      if (!section.income) {
        body['quantidadeParcelas'] = value.quantidadeParcelas;
      }
    }

    this.submitted.emit({
      kind: 'entry',
      id: editingId,
      controller: section.controller ?? '',
      body,
    });
  }

  private resetForm(row: FinanceRow | null): void {
    this.calendarOpen.set(false);
    this.form.reset({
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

    if (row && 'grupoId' in row) {
      this.form.patchValue({
        descricao: row.descricao,
        grupoId: row.grupoId,
        valor: row.valor,
        recebido: row.recebido ?? false,
        mesAno: dateValue(row.mesAno),
        inicioMesAno: dateValue(row.inicioMesAno),
        fimMesAno: dateValue(row.fimMesAno),
        contaMovimentada: row.contaMovimentada,
        quantidadeParcelas: row.quantidadeParcelas ?? 1,
      });
    } else if (row && 'nome' in row) {
      this.form.patchValue({ nome: row.nome });
    }

    this.form.markAsPristine();
    this.form.markAsUntouched();
  }
}
