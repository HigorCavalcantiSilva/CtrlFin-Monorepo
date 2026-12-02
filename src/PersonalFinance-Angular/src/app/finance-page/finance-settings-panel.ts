import { ChangeDetectionStrategy, Component, effect, input, output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { InputNumberModule } from 'primeng/inputnumber';
import { FinanceConfiguration } from '../models/finance.models';
import { FieldError } from '../shared/field-error';
import { FinanceIcon } from '../shared/finance-icon';

@Component({
  selector: 'app-finance-settings-panel',
  imports: [FieldError, FinanceIcon, InputNumberModule, ReactiveFormsModule],
  templateUrl: './finance-settings-panel.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FinanceSettingsPanel {
  readonly configuration = input<FinanceConfiguration | null>(null);
  readonly ready = input(false);
  readonly configured = input(false);
  readonly saving = input(false);
  readonly save = output<FinanceConfiguration>();

  protected readonly form = new FormGroup({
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

  protected readonly icons = {
    chartLine: 'chart-line',
    infoCircle: 'info-circle',
    wallet: 'wallet',
  } as const;

  constructor() {
    effect(() => {
      const configuration = this.configuration();
      if (configuration) {
        this.form.patchValue({
          poupancaValorAtual: configuration.poupancaValorAtual,
          fgtsValorAtual: configuration.fgtsValorAtual,
          fgtsJurosPercentual: configuration.fgtsPorcentagemJurosMensal * 100,
          fgtsSalarioPercentual: configuration.fgtsPorcentagemSalario,
        });
        this.form.markAsPristine();
      }
    });
  }

  protected submit(): void {
    if (!this.ready() || this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const configuration = this.configuration();
    this.save.emit({
      id: configuration?.id ?? 0,
      poupancaValorAtual: value.poupancaValorAtual ?? 0,
      fgtsValorAtual: value.fgtsValorAtual ?? 0,
      fgtsPorcentagemJurosMensal: (value.fgtsJurosPercentual ?? 0) / 100,
      fgtsPorcentagemSalario: value.fgtsSalarioPercentual ?? 0,
      dataUltimaAtualizacaoValores: new Date().toISOString(),
    });
  }
}
