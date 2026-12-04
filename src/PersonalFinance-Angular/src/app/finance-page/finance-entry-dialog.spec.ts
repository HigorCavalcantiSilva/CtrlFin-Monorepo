import { By } from '@angular/platform-browser';
import { TestBed } from '@angular/core/testing';
import { Select } from 'primeng/select';
import { describe, expect, it } from 'vitest';
import { FinanceGroup } from '../models/finance.models';
import { FinanceEntryDialog } from './finance-entry-dialog';
import { financeSections } from './finance-page.types';

describe('FinanceEntryDialog', () => {
  it('keeps the selected group after PrimeNG updates the form', async () => {
    await TestBed.configureTestingModule({ imports: [FinanceEntryDialog] }).compileComponents();
    const fixture = TestBed.createComponent(FinanceEntryDialog);
    const group: FinanceGroup = { id: 17, nome: 'Moradia', ativo: true };

    fixture.componentRef.setInput('section', financeSections.ganhos);
    fixture.componentRef.setInput('groups', [group]);
    fixture.componentRef.setInput('visible', true);
    fixture.detectChanges();

    const select = fixture.debugElement.query(By.directive(Select)).componentInstance as Select;
    select.onOptionSelect(new Event('click'), group);
    await fixture.whenStable();
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).not.toContain('Informe um grupo.');
    expect(fixture.nativeElement.textContent).toContain(group.nome);
    expect(select.value).toBe(group.id);
  });
});
