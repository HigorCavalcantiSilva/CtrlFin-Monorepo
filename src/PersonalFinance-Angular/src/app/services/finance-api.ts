import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import {
  ApiResponse,
  FinanceConfiguration,
  FinanceEntry,
  FinanceGroup,
  FgtsProjection,
  MonthlyProjection,
  PlanningDashboard,
} from '../models/finance.models';
import { apiUrl } from './api-url';

function unwrap<T>(response: ApiResponse<T>): T {
  if (response.codigo < 200 || response.codigo >= 300 || response.dados === null) {
    throw new Error(response.mensagem || 'A API retornou uma resposta sem dados.');
  }

  return response.dados;
}

@Injectable({ providedIn: 'root' })
export class FinanceApi {
  private readonly http = inject(HttpClient);

  listEntries(controller: string): Observable<FinanceEntry[]> {
    return this.http
      .get<ApiResponse<FinanceEntry[]>>(apiUrl(`/${controller}/ObterLista`))
      .pipe(map(unwrap));
  }

  listGroups(): Observable<FinanceGroup[]> {
    return this.http
      .get<ApiResponse<FinanceGroup[]>>(apiUrl('/Grupo/ObterLista'))
      .pipe(map(unwrap));
  }

  saveEntry(
    controller: string,
    body: Record<string, unknown>,
    id: number | null,
  ): Observable<FinanceEntry> {
    const action = id === null ? 'Inserir' : 'Atualizar';
    return this.http
      .post<ApiResponse<FinanceEntry>>(apiUrl(`/${controller}/${action}`), body)
      .pipe(map(unwrap));
  }

  registerRecurringOccurrence(
    controller: 'GanhoRecorrente' | 'GastoRecorrente',
    id: number,
    month: number,
    year: number,
  ): Observable<FinanceEntry> {
    const url = apiUrl(`/${controller}/RegistrarOcorrencia/${id}`);
    if (controller === 'GanhoRecorrente') {
      return this.http
        .post<ApiResponse<FinanceEntry>>(url, {}, { params: { mes: month, ano: year, recebido: true } })
        .pipe(map(unwrap));
    }

    return this.http
      .post<ApiResponse<FinanceEntry>>(url, {}, { params: { mes: month, ano: year, pago: true } })
      .pipe(map(unwrap));
  }

  updateRecurringOccurrenceValue(
    controller: 'GanhoRecorrente' | 'GastoRecorrente',
    id: number,
    month: number,
    year: number,
    value: number,
  ): Observable<FinanceEntry> {
    return this.http
      .put<ApiResponse<FinanceEntry>>(
        apiUrl(`/${controller}/AtualizarValorOcorrencia/${id}`),
        {},
        { params: { mes: month, ano: year, valor: value } },
      )
      .pipe(map(unwrap));
  }

  saveGroup(body: Record<string, unknown>, id: number | null): Observable<FinanceGroup> {
    const action = id === null ? 'Inserir' : 'Atualizar';
    return this.http
      .post<ApiResponse<FinanceGroup>>(apiUrl(`/Grupo/${action}`), body)
      .pipe(map(unwrap));
  }

  delete(controller: string, id: number): Observable<string> {
    return this.http
      .post<ApiResponse<string>>(apiUrl(`/${controller}/Deletar/${id}`), {})
      .pipe(map(unwrap));
  }

  getConfiguration(): Observable<FinanceConfiguration> {
    return this.http
      .get<ApiResponse<FinanceConfiguration>>(apiUrl('/Configuracao/ObterConfiguracao'))
      .pipe(map(unwrap));
  }

  saveConfiguration(configuration: FinanceConfiguration): Observable<FinanceConfiguration> {
    return this.http
      .put<ApiResponse<FinanceConfiguration>>(
        apiUrl('/Configuracao/SalvarConfiguracao'),
        configuration,
      )
      .pipe(map(unwrap));
  }

  getCurrentProjection(): Observable<MonthlyProjection> {
    return this.http
      .get<ApiResponse<MonthlyProjection>>(
        apiUrl('/ProjecaoFinanceira/ObterFinancasMesAtual'),
      )
      .pipe(map(unwrap));
  }

  getPlanningDashboard(months: number): Observable<PlanningDashboard> {
    return this.http
      .get<ApiResponse<PlanningDashboard>>(
        apiUrl('/ProjecaoFinanceira/ObterPainelPlanejamento'),
        { params: { quantidadeMesesProvisionados: months } },
      )
      .pipe(map(unwrap));
  }

  getFutureProjections(months: number): Observable<MonthlyProjection[]> {
    return this.http
      .get<ApiResponse<MonthlyProjection[]>>(
        apiUrl('/ProjecaoFinanceira/ObterFinancasMesesPosterioresProvisionado'),
        { params: { quantidadeMesesProvisionados: months } },
      )
      .pipe(map(unwrap));
  }

  getFutureFgts(months: number): Observable<FgtsProjection[]> {
    return this.http
      .get<ApiResponse<FgtsProjection[]>>(
        apiUrl('/ProjecaoFinanceira/ObterFGTSMesesPosterioresProvisionado'),
        { params: { quantidadeMesesProvisionados: months } },
      )
      .pipe(map(unwrap));
  }
}
