export interface ApiResponse<T> {
  codigo: number;
  mensagem: string;
  dados: T | null;
}

export interface FinanceGroup {
  id: number;
  nome: string;
  ativo: boolean;
}

export interface FinanceEntry {
  id: number;
  grupoId: number;
  descricao: string;
  valor: number;
  recebido?: boolean;
  contaMovimentada: number;
  ativo: boolean;
  mesAno?: string;
  inicioMesAno?: string | null;
  fimMesAno?: string | null;
  quantidadeParcelas?: number;
  atualParcela?: number | null;
  totalParcelas?: number | null;
  gastoParcelaInicialId?: number | null;
  ganhoRecorrenteId?: number | null;
  gastoRecorrenteId?: number | null;
}

export interface FinanceConfiguration {
  id: number;
  poupancaValorAtual: number;
  fgtsValorAtual: number;
  fgtsPorcentagemJurosMensal: number;
  fgtsPorcentagemSalario: number;
  dataUltimaAtualizacaoValores: string;
}

export interface MonthlyTotals {
  valorTotalGanho: number;
  valorTotalGasto: number;
  valorPoupancaAnterior: number;
  valorPoupancaAtual: number;
}

export interface MonthlyProjection {
  mes: number;
  ano: number;
  ganhos: FinanceEntry[];
  ganhosRecorrentes: FinanceEntry[];
  gastos: FinanceEntry[];
  gastosRecorrentes: FinanceEntry[];
  totaisMes: MonthlyTotals | null;
}

export interface FgtsProjection {
  mes: number;
  ano: number;
  valorFGTS: number;
}

export interface PlanningDashboard {
  mesAtual: MonthlyProjection;
  mesesPosteriores: MonthlyProjection[];
  fgtsMesesPosteriores: FgtsProjection[];
  saldoFgtsAtual: number | null;
  erroFgts: string | null;
  grupos: FinanceGroup[];
}
