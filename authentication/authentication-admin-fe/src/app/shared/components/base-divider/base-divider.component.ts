import { Component, ChangeDetectionStrategy, input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzDividerModule } from 'ng-zorro-antd/divider';

@Component({
  selector: 'app-base-divider',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzDividerModule],
  template: `
    <nz-divider
      [nzDashed]="dashed()"
      [nzType]="type()"
      [nzOrientation]="orientation()"
      [nzPlain]="plain()"
    >
      <ng-content />
    </nz-divider>
  `,
})
export class BaseDividerComponent {
  readonly dashed = input(false);
  readonly type = input<'horizontal' | 'vertical'>('horizontal');
  readonly orientation = input<'left' | 'right' | 'center'>('center');
  readonly plain = input(false);
}
