import { Component, ChangeDetectionStrategy, input, output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ThemeType } from '@ant-design/icons-angular';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import { UiButtonType } from '../../types/status.type';

@Component({
  selector: 'app-base-button',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzButtonModule, NzIconModule, NzTooltipModule],
  template: `
    <button
      nz-button
      [nzType]="type()"
      [nzSize]="size()"
      [nzDanger]="danger()"
      [nzLoading]="loading()"
      [nzBlock]="block()"
      [nzGhost]="ghost()"
      [nzShape]="shape()"
      [disabled]="disabled()"
      [nz-tooltip]="tooltip() || null"
      [nzTooltipPlacement]="tooltipPlacement()"
      [attr.type]="htmlType()"
      [class.sui-btn--icon-only]="iconOnly()"
      (click)="clicked.emit($event)"
    >
      @if (icon()) {
        <span nz-icon [nzType]="icon()!" [nzTheme]="iconTheme()"></span>
      }
      @if (!iconOnly()) {
        <ng-content />
      }
    </button>
  `,
  styles: `
    :host {
      display: inline-flex;
      vertical-align: middle;
    }
    :host ::ng-deep .ant-btn {
      border-radius: var(--radius-md, 6px);
      height: var(--control-height, 36px);
      font-size: 13px;
      font-weight: 500;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      gap: 6px;
      box-shadow: none;
    }
    :host ::ng-deep .ant-btn-sm {
      height: var(--control-height-sm, 28px);
      font-size: 12px;
    }
    :host ::ng-deep .ant-btn-lg {
      height: var(--control-height-lg, 40px);
    }
    :host ::ng-deep .ant-btn-primary {
      background: var(--color-primary, #2563eb);
      border-color: var(--color-primary, #2563eb);
    }
    :host ::ng-deep .ant-btn-primary:not(:disabled):hover {
      background: var(--color-primary-hover, #1d4ed8) !important;
      border-color: var(--color-primary-hover, #1d4ed8) !important;
    }
    :host ::ng-deep .sui-btn--icon-only.ant-btn {
      width: 36px;
      height: 36px;
      min-width: 36px;
      padding: 0;
    }
    :host ::ng-deep .sui-btn--icon-only.ant-btn-sm {
      width: 28px;
      height: 28px;
      min-width: 28px;
    }
    :host ::ng-deep .sui-btn--icon-only.ant-btn-lg {
      width: 40px;
      height: 40px;
      min-width: 40px;
    }
  `,
})
export class BaseButtonComponent {
  readonly type = input<UiButtonType>('default');
  readonly size = input<'large' | 'small' | 'default'>('default');
  readonly danger = input(false);
  readonly loading = input(false);
  readonly disabled = input(false);
  readonly block = input(false);
  readonly ghost = input(false);
  readonly icon = input<string | null>(null);
  readonly iconTheme = input<ThemeType>('outline');
  /** Render only icon (no text slot). Prefer with tooltip. */
  readonly iconOnly = input(false);
  readonly shape = input<'circle' | 'round' | null>(null);
  readonly tooltip = input<string>('');
  readonly tooltipPlacement = input<'top' | 'left' | 'right' | 'bottom'>('top');
  readonly htmlType = input<'button' | 'submit' | 'reset'>('button');

  readonly clicked = output<MouseEvent>();
}
