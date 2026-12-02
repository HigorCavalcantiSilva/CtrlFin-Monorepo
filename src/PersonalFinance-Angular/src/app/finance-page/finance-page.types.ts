import { FinanceEntry, FinanceGroup } from '../models/finance.models';

export type SectionKey =
  | 'planejamento'
  | 'ganhos'
  | 'ganhos-recorrentes'
  | 'gastos'
  | 'gastos-recorrentes'
  | 'configuracoes'
  | 'grupos';

export type SectionKind = 'planning' | 'entries' | 'settings' | 'groups';

export interface FinanceSection {
  key: SectionKey;
  title: string;
  description: string;
  kind: SectionKind;
  controller?: string;
  recurring?: boolean;
  income?: boolean;
}

export type FinanceRow = FinanceEntry | FinanceGroup;

export const financeSections: Record<SectionKey, FinanceSection> = {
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

export const financeAccounts = [
  { label: 'Conta corrente', value: 0 },
  { label: 'Poupança', value: 1 },
  { label: 'FGTS', value: 2 },
];
