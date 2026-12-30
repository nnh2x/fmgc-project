import {
  Component,
  ChangeDetectionStrategy,
  input,
  output,
  model,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzDrawerModule } from 'ng-zorro-antd/drawer';

@Component({
  selector: 'app-base-drawer',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzDrawerModule],
  template: `
    <nz-drawer
      [nzVisible]="open()"
      [nzTitle]="title()"
      [nzPlacement]="placement()"
      [nzWidth]="width()"
      [nzClosable]="closable()"
      [nzMaskClosable]="maskClosable()"
      (nzOnClose)="onClose()"
    >
      <ng-container *nzDrawerContent>
        <ng-content />
      </ng-container>
      @if (showFooter()) {
        <ng-container *nzDrawerFooter>
          <ng-content select="[footer]" />
        </ng-container>
      }
    </nz-drawer>
  `,
})
export class BaseDrawerComponent {
  readonly open = model(false);
  readonly title = input('');
  readonly placement = input<'left' | 'right' | 'top' | 'bottom'>('right');
  readonly width = input<number | string>(378);
  readonly closable = input(true);
  readonly maskClosable = input(true);
  readonly showFooter = input(false);

  readonly closed = output<void>();

  onClose(): void {
    this.open.set(false);
    this.closed.emit();
  }
}
