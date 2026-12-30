import { Component, ChangeDetectionStrategy, input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzAvatarModule } from 'ng-zorro-antd/avatar';

@Component({
  selector: 'app-base-avatar',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzAvatarModule],
  template: `
    <nz-avatar
      [nzSrc]="src() || undefined"
      [nzText]="text() || undefined"
      [nzIcon]="!src() && !text() ? icon() : undefined"
      [nzSize]="size()"
      [nzShape]="shape()"
      [nzGap]="gap()"
    />
  `,
})
export class BaseAvatarComponent {
  readonly src = input('');
  readonly text = input('');
  readonly icon = input('user');
  readonly size = input<'large' | 'small' | 'default' | number>('default');
  readonly shape = input<'circle' | 'square'>('circle');
  readonly gap = input(4);
}
