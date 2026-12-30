import { Component, ChangeDetectionStrategy, input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzStatisticModule } from 'ng-zorro-antd/statistic';
import { NzIconModule } from 'ng-zorro-antd/icon';

@Component({
  selector: 'app-base-statistic',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzStatisticModule, NzIconModule],
  template: `
    <div class="sui-stat">
      <nz-statistic
        [nzTitle]="title()"
        [nzValue]="value()"
        [nzPrefix]="prefix() || undefined"
        [nzSuffix]="suffix() || undefined"
        [nzValueStyle]="valueStyle()"
      />
      @if (icon()) {
        <span class="sui-stat__icon" nz-icon [nzType]="icon()!" nzTheme="outline"></span>
      }
    </div>
  `,
  styles: `
    .sui-stat {
      position: relative;
      display: flex;
      align-items: center;
      justify-content: space-between;
    }
    .sui-stat__icon {
      font-size: 28px;
      color: var(--sui-color-text-tertiary);
    }
  `,
})
export class BaseStatisticComponent {
  readonly title = input('');
  readonly value = input<string | number>(0);
  readonly prefix = input('');
  readonly suffix = input('');
  readonly icon = input<string | null>(null);
  readonly valueStyle = input<Record<string, string>>({});
}
