import { Component, ChangeDetectionStrategy, input, output, model } from '@angular/core';
import { CommonModule } from '@angular/common';

export interface BaseTabItem {
  key: string;
  title: string;
  disabled?: boolean;
  closable?: boolean;
}

/**
 * Lightweight tabs — pure CSS/Tailwind to avoid ng-zorro tabs module friction.
 * For advanced cases, feature can use nz-tabs directly.
 */
@Component({
  selector: 'app-base-tabs',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule],
  template: `
    <div class="sui-tabs" [class.sui-tabs--card]="type() === 'card'">
      <div class="sui-tabs__nav" role="tablist">
        @for (tab of tabs(); track tab.key) {
          <button
            type="button"
            role="tab"
            class="sui-tabs__tab"
            [class.is-active]="activeKey() === tab.key"
            [disabled]="!!tab.disabled"
            (click)="select(tab.key)"
          >
            {{ tab.title }}
            @if (tab.closable) {
              <span class="sui-tabs__close" (click)="close(tab.key, $event)">×</span>
            }
          </button>
        }
      </div>
      <div class="sui-tabs__content">
        <ng-content />
      </div>
    </div>
  `,
  styles: `
    .sui-tabs__nav {
      display: flex;
      gap: 4px;
      border-bottom: 1px solid var(--sui-color-border-secondary, #f0f0f0);
      margin-bottom: 12px;
    }
    .sui-tabs__tab {
      position: relative;
      border: 0;
      background: transparent;
      padding: 8px 14px;
      cursor: pointer;
      font-size: 14px;
      color: var(--sui-color-text-secondary);
      border-radius: 6px 6px 0 0;
    }
    .sui-tabs__tab.is-active {
      color: var(--sui-color-primary, #1677ff);
      font-weight: 500;
    }
    .sui-tabs__tab.is-active::after {
      content: '';
      position: absolute;
      left: 0;
      right: 0;
      bottom: -1px;
      height: 2px;
      background: var(--sui-color-primary, #1677ff);
    }
    .sui-tabs--card .sui-tabs__tab.is-active {
      background: #fff;
      border: 1px solid var(--sui-color-border-secondary, #f0f0f0);
      border-bottom-color: #fff;
    }
    .sui-tabs__close {
      margin-left: 6px;
      opacity: 0.6;
    }
    .sui-tabs__close:hover {
      opacity: 1;
    }
  `,
})
export class BaseTabsComponent {
  readonly tabs = input<BaseTabItem[]>([]);
  readonly activeKey = model<string>('');
  readonly type = input<'line' | 'card' | 'editable-card'>('line');
  readonly size = input<'large' | 'small' | 'default'>('default');

  readonly tabChange = output<string>();
  readonly tabClose = output<string>();

  select(key: string): void {
    this.activeKey.set(key);
    this.tabChange.emit(key);
  }

  close(key: string, event: MouseEvent): void {
    event.stopPropagation();
    this.tabClose.emit(key);
  }
}
