import { ChangeDetectionStrategy, Component, effect, input, signal } from '@angular/core';
import { AbstractControl } from '@angular/forms';

@Component({
  selector: 'app-field-error',
  template: '@if (message()) { <small class="field-error" role="alert">{{ message() }}</small> }',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FieldError {
  readonly control = input.required<AbstractControl>();
  readonly field = input.required<string>();

  protected readonly message = signal<string | null>(null);

  constructor() {
    effect((onCleanup) => {
      const control = this.control();
      const subscription = control.events.subscribe(() => this.updateMessage(control));
      this.updateMessage(control);
      onCleanup(() => subscription.unsubscribe());
    });
  }

  private updateMessage(control: AbstractControl): void {
    if (!control.touched || control.valid) {
      this.message.set(null);
      return;
    }
    if (control.hasError('required')) {
      this.message.set(`Informe ${this.field()}.`);
      return;
    }

    const minimum = control.getError('min')?.min;
    if (typeof minimum === 'number') {
      const formattedMinimum = new Intl.NumberFormat('pt-BR').format(minimum);
      this.message.set(`O mínimo para ${this.field()} é ${formattedMinimum}.`);
      return;
    }

    this.message.set(`Confira o campo ${this.field()}.`);
  }
}
