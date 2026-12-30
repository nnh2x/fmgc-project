import { Component, ChangeDetectionStrategy, input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzSpinModule } from 'ng-zorro-antd/spin';

@Component({
  selector: 'app-base-card',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzCardModule, NzSpinModule],
  template: `
    <nz-card
      class="sui-card"
      [class.sui-card--shadow]="shadow()"
      [class.sui-card--borderless]="!bordered()"
      [nzTitle]="title() || undefined"
      [nzExtra]="extraTpl"
      [nzBordered]="bordered()"
      [nzSize]="size()"
      [nzLoading]="loading()"
    >
      @if (subtitle()) {
        <p class="sui-card__subtitle">{{ subtitle() }}</p>
      }
      <ng-content />
      <ng-content select="[footer]" />
    </nz-card>
    <ng-template #extraTpl>
      <ng-content select="[actions]" />
    </ng-template>
  `,
  styles: `
    :host { display: block; }
    .sui-card {
      border-radius: var(--sui-radius-lg, 8px);
    }
    .sui-card--shadow {
      box-shadow: var(--sui-shadow-sm);
    }
    .sui-card__subtitle {
      margin: -8px 0 12px;
      color: var(--sui-color-text-secondary);
      font-size: var(--sui-font-size-sm);
    }
  `,
})
export class BaseCardComponent {
  readonly title = input('');
  readonly subtitle = input('');
  readonly loading = input(false);
  readonly bordered = input(true);
  readonly shadow = input(false);
  readonly size = input<'default' | 'small'>('default');
}
