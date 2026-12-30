import { Component, ChangeDetectionStrategy, input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzSkeletonModule } from 'ng-zorro-antd/skeleton';

@Component({
  selector: 'app-base-skeleton',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzSkeletonModule],
  template: `
    <nz-skeleton
      [nzActive]="active()"
      [nzAvatar]="avatar()"
      [nzTitle]="title()"
      [nzParagraph]="{ rows: rows() }"
    />
  `,
})
export class BaseSkeletonComponent {
  readonly active = input(true);
  readonly avatar = input(false);
  readonly title = input(true);
  readonly rows = input(3);
}
