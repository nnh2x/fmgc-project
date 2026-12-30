import { Component, ChangeDetectionStrategy, input } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  BaseBreadcrumbComponent,
  BaseBreadcrumbItem,
} from '../base-breadcrumb/base-breadcrumb.component';

/**
 * Shared page header — title, description, breadcrumbs, actions.
 * Compact enterprise SaaS density.
 */
@Component({
  selector: 'app-page-header',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, BaseBreadcrumbComponent],
  template: `
    <header class="page-header">
      @if (breadcrumbs().length) {
        <app-base-breadcrumb [items]="breadcrumbs()" class="page-header__crumb" />
      }
      <div class="page-header__row">
        <div class="page-header__left">
          <h1 class="page-header__title">{{ title() }}</h1>
          @if (description()) {
            <p class="page-header__desc">{{ description() }}</p>
          }
        </div>
        <div class="page-header__actions">
          <ng-content select="[actions]" />
          <ng-content />
        </div>
      </div>
    </header>
  `,
  styleUrl: './page-header.component.scss',
})
export class PageHeaderComponent {
  readonly title = input.required<string>();
  readonly description = input('');
  readonly breadcrumbs = input<BaseBreadcrumbItem[]>([]);
}
