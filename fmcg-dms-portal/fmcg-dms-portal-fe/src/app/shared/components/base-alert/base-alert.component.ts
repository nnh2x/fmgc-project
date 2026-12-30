import { Component, ChangeDetectionStrategy, input, output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzAlertModule } from 'ng-zorro-antd/alert';

@Component({
  selector: 'app-base-alert',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzAlertModule],
  template: `
    <nz-alert
      [nzType]="type()"
      [nzMessage]="message()"
      [nzDescription]="description() || null"
      [nzShowIcon]="showIcon()"
      [nzCloseable]="closable()"
      [nzBanner]="banner()"
      (nzOnClose)="closed.emit()"
    />
  `,
})
export class BaseAlertComponent {
  readonly type = input<'success' | 'info' | 'warning' | 'error'>('info');
  readonly message = input('');
  readonly description = input('');
  readonly showIcon = input(true);
  readonly closable = input(false);
  readonly banner = input(false);
  readonly closed = output<void>();
}
