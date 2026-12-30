import { Component, ChangeDetectionStrategy, input, output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';

@Component({
  selector: 'app-base-popconfirm',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzPopconfirmModule],
  template: `
    <span
      nz-popconfirm
      [nzPopconfirmTitle]="title()"
      [nzOkText]="okText()"
      [nzCancelText]="cancelText()"
      [nzOkDanger]="danger()"
      [nzCondition]="disabled()"
      (nzOnConfirm)="confirmed.emit()"
      (nzOnCancel)="cancelled.emit()"
    >
      <ng-content />
    </span>
  `,
})
export class BasePopconfirmComponent {
  readonly title = input('Bạn có chắc chắn?');
  readonly okText = input('Xác nhận');
  readonly cancelText = input('Hủy');
  readonly danger = input(false);
  /** When true, popconfirm is skipped (nzCondition=true means no confirm) */
  readonly disabled = input(false);

  readonly confirmed = output<void>();
  readonly cancelled = output<void>();
}
