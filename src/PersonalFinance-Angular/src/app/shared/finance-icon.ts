import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { ArrowDownLeft } from '@primeicons/angular/arrow-down-left';
import { ArrowUpRight } from '@primeicons/angular/arrow-up-right';
import { Bars } from '@primeicons/angular/bars';
import { BuildingColumns } from '@primeicons/angular/building-columns';
import { Calendar } from '@primeicons/angular/calendar';
import { ChartLine } from '@primeicons/angular/chart-line';
import { ChartPie } from '@primeicons/angular/chart-pie';
import { Cog } from '@primeicons/angular/cog';
import { Dollar } from '@primeicons/angular/dollar';
import { EllipsisH } from '@primeicons/angular/ellipsis-h';
import { ExclamationTriangle } from '@primeicons/angular/exclamation-triangle';
import { Folder } from '@primeicons/angular/folder';
import { Inbox } from '@primeicons/angular/inbox';
import { InfoCircle } from '@primeicons/angular/info-circle';
import { Pencil } from '@primeicons/angular/pencil';
import { Plus } from '@primeicons/angular/plus';
import { Refresh } from '@primeicons/angular/refresh';
import { Search } from '@primeicons/angular/search';
import { Sparkles } from '@primeicons/angular/sparkles';
import { Times } from '@primeicons/angular/times';
import { Trash } from '@primeicons/angular/trash';
import { Users } from '@primeicons/angular/users';
import { Wallet } from '@primeicons/angular/wallet';

export type FinanceIconName =
  | 'arrow-down-left'
  | 'arrow-up-right'
  | 'bars'
  | 'building-columns'
  | 'calendar'
  | 'chart-line'
  | 'chart-pie'
  | 'cog'
  | 'dollar'
  | 'ellipsis-h'
  | 'exclamation-triangle'
  | 'folder'
  | 'inbox'
  | 'info-circle'
  | 'pencil'
  | 'plus'
  | 'refresh'
  | 'search'
  | 'sparkles'
  | 'times'
  | 'trash'
  | 'users'
  | 'wallet';

@Component({
  selector: 'app-finance-icon',
  imports: [
    ArrowDownLeft,
    ArrowUpRight,
    Bars,
    BuildingColumns,
    Calendar,
    ChartLine,
    ChartPie,
    Cog,
    Dollar,
    EllipsisH,
    ExclamationTriangle,
    Folder,
    Inbox,
    InfoCircle,
    Pencil,
    Plus,
    Refresh,
    Search,
    Sparkles,
    Times,
    Trash,
    Users,
    Wallet,
  ],
  template: `
    @switch (name()) {
      @case ('arrow-down-left') { <svg data-p-icon="arrow-down-left" [size]="size()" aria-hidden="true"></svg> }
      @case ('arrow-up-right') { <svg data-p-icon="arrow-up-right" [size]="size()" aria-hidden="true"></svg> }
      @case ('bars') { <svg data-p-icon="bars" [size]="size()" aria-hidden="true"></svg> }
      @case ('building-columns') { <svg data-p-icon="building-columns" [size]="size()" aria-hidden="true"></svg> }
      @case ('calendar') { <svg data-p-icon="calendar" [size]="size()" aria-hidden="true"></svg> }
      @case ('chart-line') { <svg data-p-icon="chart-line" [size]="size()" aria-hidden="true"></svg> }
      @case ('chart-pie') { <svg data-p-icon="chart-pie" [size]="size()" aria-hidden="true"></svg> }
      @case ('cog') { <svg data-p-icon="cog" [size]="size()" aria-hidden="true"></svg> }
      @case ('dollar') { <svg data-p-icon="dollar" [size]="size()" aria-hidden="true"></svg> }
      @case ('ellipsis-h') { <svg data-p-icon="ellipsis-h" [size]="size()" aria-hidden="true"></svg> }
      @case ('exclamation-triangle') { <svg data-p-icon="exclamation-triangle" [size]="size()" aria-hidden="true"></svg> }
      @case ('folder') { <svg data-p-icon="folder" [size]="size()" aria-hidden="true"></svg> }
      @case ('inbox') { <svg data-p-icon="inbox" [size]="size()" aria-hidden="true"></svg> }
      @case ('info-circle') { <svg data-p-icon="info-circle" [size]="size()" aria-hidden="true"></svg> }
      @case ('pencil') { <svg data-p-icon="pencil" [size]="size()" aria-hidden="true"></svg> }
      @case ('plus') { <svg data-p-icon="plus" [size]="size()" aria-hidden="true"></svg> }
      @case ('refresh') { <svg data-p-icon="refresh" [size]="size()" aria-hidden="true"></svg> }
      @case ('search') { <svg data-p-icon="search" [size]="size()" aria-hidden="true"></svg> }
      @case ('sparkles') { <svg data-p-icon="sparkles" [size]="size()" aria-hidden="true"></svg> }
      @case ('times') { <svg data-p-icon="times" [size]="size()" aria-hidden="true"></svg> }
      @case ('trash') { <svg data-p-icon="trash" [size]="size()" aria-hidden="true"></svg> }
      @case ('users') { <svg data-p-icon="users" [size]="size()" aria-hidden="true"></svg> }
      @case ('wallet') { <svg data-p-icon="wallet" [size]="size()" aria-hidden="true"></svg> }
    }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FinanceIcon {
  readonly name = input.required<FinanceIconName>();
  readonly size = input<number>(20);
}
