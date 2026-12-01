import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './auth-guard';

const loadFinancePage = () =>
  import('./finance-page/finance-page').then((module) => module.FinancePage);
const loadAuthPage = () =>
  import('./auth-page/auth-page').then((module) => module.AuthPage);
const loadFinanceShell = () =>
  import('./finance-shell/finance-shell').then((module) => module.FinanceShell);

export const routes: Routes = [
  { path: 'login', loadComponent: loadAuthPage, canActivate: [guestGuard] },
  {
    path: '',
    loadComponent: loadFinanceShell,
    canActivate: [authGuard],
    canActivateChild: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'planejamento' },
      { path: 'planejamento', loadComponent: loadFinancePage, data: { section: 'planejamento' } },
      { path: 'ganhos', loadComponent: loadFinancePage, data: { section: 'ganhos' } },
      {
        path: 'ganhos-recorrentes',
        loadComponent: loadFinancePage,
        data: { section: 'ganhos-recorrentes' },
      },
      { path: 'gastos', loadComponent: loadFinancePage, data: { section: 'gastos' } },
      {
        path: 'gastos-recorrentes',
        loadComponent: loadFinancePage,
        data: { section: 'gastos-recorrentes' },
      },
      {
        path: 'configuracoes',
        loadComponent: loadFinancePage,
        data: { section: 'configuracoes' },
      },
      { path: 'grupos', loadComponent: loadFinancePage, data: { section: 'grupos' } },
    ],
  },
  { path: '**', redirectTo: 'planejamento' },
];
