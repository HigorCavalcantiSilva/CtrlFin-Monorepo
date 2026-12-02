import { FormControl, Validators } from '@angular/forms';
import { TestBed } from '@angular/core/testing';
import { describe, expect, it } from 'vitest';
import { FieldError } from './field-error';

describe('FieldError', () => {
  it('shows the field-specific message after the invalid control is touched', async () => {
    await TestBed.configureTestingModule({ imports: [FieldError] }).compileComponents();
    const fixture = TestBed.createComponent(FieldError);
    const control = new FormControl('', Validators.required);

    fixture.componentRef.setInput('control', control);
    fixture.componentRef.setInput('field', 'a descrição');
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent.trim()).toBe('');

    control.markAsTouched();
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent.trim()).toBe('Informe a descrição.');
  });
});
