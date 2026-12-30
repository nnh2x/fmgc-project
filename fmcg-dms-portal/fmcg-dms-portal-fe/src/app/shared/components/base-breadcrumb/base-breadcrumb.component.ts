import { Component, ChangeDetectionStrategy, input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { NzBreadCrumbModule } from 'ng-zorro-antd/breadcrumb';
import { NzIconModule } from 'ng-zorro-antd/icon';

export interface BaseBreadcrumbItem {
  label: string;
  link?: string;
  icon?: string;
}

@Component({
  selector: 'app-base-breadcrumb',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, RouterLink, NzBreadCrumbModule, NzIconModule],
  template: `
    <nz-breadcrumb class="sui-breadcrumb" [nzSeparator]="separatorTpl">
      @for (item of items(); track $index; let last = $last) {
        <nz-breadcrumb-item>
          @if (item.link && !last) {
            <a [routerLink]="item.link" class="sui-breadcrumb__link">
              @if (item.icon) {
                <span nz-icon [nzType]="item.icon" nzTheme="outline" class="sui-breadcrumb__icon"></span>
              }
              {{ item.label }}
            </a>
          } @else {
            <span class="sui-breadcrumb__current">
              @if (item.icon) {
                <span nz-icon [nzType]="item.icon" nzTheme="outline" class="sui-breadcrumb__icon"></span>
              }
              {{ item.label }}
            </span>
          }
        </nz-breadcrumb-item>
      }
    </nz-breadcrumb>
    <ng-template #separatorTpl>
      <span class="sui-breadcrumb__sep">/</span>
    </ng-template>
  `,
  styles: `
    :host {
      display: block;
      line-height: 1;
    }

    .sui-breadcrumb {
      font-size: 12px !important;
      line-height: 20px !important;
    }

    :host ::ng-deep .ant-breadcrumb {
      font-size: 12px;
      line-height: 20px;
      color: var(--color-text-secondary, #667085);
    }

    :host ::ng-deep .ant-breadcrumb li {
      display: inline-flex;
      align-items: center;
    }

    :host ::ng-deep .ant-breadcrumb a {
      color: var(--color-text-secondary, #667085);
      transition: color 0.15s;
    }

    :host ::ng-deep .ant-breadcrumb a:hover {
      color: var(--color-primary, #2563eb);
    }

    .sui-breadcrumb__link,
    .sui-breadcrumb__current {
      display: inline-flex;
      align-items: center;
      gap: 4px;
    }

    .sui-breadcrumb__current {
      color: var(--color-text-primary, #172033);
      font-weight: 500;
    }

    .sui-breadcrumb__icon {
      font-size: 12px;
    }

    .sui-breadcrumb__sep {
      color: var(--color-text-tertiary, #98a2b3);
      margin: 0 2px;
      font-weight: 400;
    }
  `,
})
export class BaseBreadcrumbComponent {
  readonly items = input<BaseBreadcrumbItem[]>([]);
  readonly separator = input('/');
}
