import { Component, ChangeDetectionStrategy, input, output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { BaseButtonComponent } from '../base-button/base-button.component';

@Component({
  selector: 'app-base-empty',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzEmptyModule, BaseButtonComponent],
  template: `
    <div class="sui-empty">
      <nz-empty [nzNotFoundContent]="message()" />
      @if (description()) {
        <p class="sui-empty__desc">{{ description() }}</p>
      }
      @if (actionLabel()) {
        <div class="sui-empty__action">
          <app-base-button type="primary" (clicked)="action.emit()">
            {{ actionLabel() }}
          </app-base-button>
        </div>
      }
    </div>
  `,
  styles: `
    .sui-empty {
      padding: 32px 16px;
      text-align: center;
    }
    .sui-empty__desc {
      margin: 8px 0 0;
      color: var(--sui-color-text-tertiary);
      font-size: var(--sui-font-size-sm);
    }
    .sui-empty__action {
      margin-top: 16px;
    }
  `,
})
export class BaseEmptyComponent {
  readonly message = input('Không có dữ liệu');
  readonly description = input('');
  readonly actionLabel = input('');
  readonly action = output<void>();
}
