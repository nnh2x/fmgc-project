import {
  Component,
  ChangeDetectionStrategy,
  input,
  output,
  model,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzModalModule } from 'ng-zorro-antd/modal';
@Component({
  selector: 'app-base-modal',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzModalModule],
  template: `
    <nz-modal
      [nzVisible]="open()"
      [nzTitle]="title()"
      [nzWidth]="width()"
      [nzCentered]="centered()"
      [nzMaskClosable]="maskClosable()"
      [nzClosable]="closable()"
      [nzOkLoading]="confirmLoading()"
      [nzOkText]="showFooter() ? okText() : null"
      [nzCancelText]="showFooter() ? cancelText() : null"
      [nzOkDisabled]="okDisabled()"
      (nzOnOk)="onOk()"
      (nzOnCancel)="onCancel()"
      (nzVisibleChange)="open.set($event)"
    >
      <ng-container *nzModalContent>
        <ng-content />
      </ng-container>
    </nz-modal>
  `,
})
export class BaseModalComponent {
  readonly open = model(false);
  readonly title = input('Thông báo');
  readonly width = input<number | string>(520);
  readonly centered = input(false);
  readonly maskClosable = input(true);
  readonly closable = input(true);
  readonly confirmLoading = input(false);
  readonly okText = input('Xác nhận');
  readonly cancelText = input('Hủy');
  readonly okDisabled = input(false);
  readonly showFooter = input(true);

  readonly confirmed = output<void>();
  readonly cancelled = output<void>();

  onOk(): void {
    this.confirmed.emit();
  }

  onCancel(): void {
    this.open.set(false);
    this.cancelled.emit();
  }
}
