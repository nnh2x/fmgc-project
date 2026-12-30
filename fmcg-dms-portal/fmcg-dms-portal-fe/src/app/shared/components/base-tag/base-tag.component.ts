import { Component, ChangeDetectionStrategy, input, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzIconModule } from 'ng-zorro-antd/icon';
import {
  STATUS_COLOR_MAP,
  STATUS_LABEL_MAP,
  UiStatus,
} from '../../types/status.type';

@Component({
  selector: 'app-base-tag',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzTagModule, NzIconModule],
  template: `
    <nz-tag [nzColor]="resolvedColor()">
      @if (icon()) {
        <span nz-icon [nzType]="icon()!" nzTheme="outline" class="mr-1"></span>
      }
      {{ displayLabel() }}
    </nz-tag>
  `,
  styles: `
    :host {
      display: inline-flex;
    }
    :host ::ng-deep .ant-tag {
      margin-inline-end: 0;
      border-radius: 999px;
      padding-inline: 8px;
      font-size: 12px;
      line-height: 20px;
      border: 0;
      font-weight: 500;
    }
  `,
})
export class BaseTagComponent {
  readonly label = input<string>('');
  readonly status = input<UiStatus | string>('default');
  readonly color = input<string | null>(null);
  readonly icon = input<string | null>(null);

  readonly resolvedColor = computed(() => {
    if (this.color()) return this.color()!;
    const s = this.status() as UiStatus;
    return STATUS_COLOR_MAP[s] ?? 'default';
  });

  readonly displayLabel = computed(() => {
    if (this.label()) return this.label();
    const s = this.status() as UiStatus;
    return STATUS_LABEL_MAP[s] ?? String(this.status());
  });
}
