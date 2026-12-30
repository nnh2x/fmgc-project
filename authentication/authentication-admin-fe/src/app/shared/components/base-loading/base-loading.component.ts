import { Component, ChangeDetectionStrategy, input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzSkeletonModule } from 'ng-zorro-antd/skeleton';

@Component({
  selector: 'app-base-loading',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzSpinModule, NzSkeletonModule],
  template: `
    @if (mode() === 'skeleton') {
      <nz-skeleton [nzActive]="true" [nzParagraph]="{ rows: rows() }" />
    } @else if (mode() === 'overlay') {
      <div class="sui-loading-overlay" [class.is-active]="loading()">
        <ng-content />
        @if (loading()) {
          <div class="sui-loading-overlay__mask">
            <nz-spin [nzTip]="tip()" />
          </div>
        }
      </div>
    } @else {
      @if (loading()) {
        <div class="sui-loading-inline">
          <nz-spin [nzTip]="tip()" [nzSimple]="!tip()" />
        </div>
      } @else {
        <ng-content />
      }
    }
  `,
  styles: `
    .sui-loading-inline {
      display: flex;
      justify-content: center;
      padding: 48px 16px;
    }
    .sui-loading-overlay {
      position: relative;
      min-height: 80px;
    }
    .sui-loading-overlay__mask {
      position: absolute;
      inset: 0;
      display: flex;
      align-items: center;
      justify-content: center;
      background: rgba(255, 255, 255, 0.6);
      z-index: 10;
    }
    :host-context(.dark) .sui-loading-overlay__mask {
      background: rgba(0, 0, 0, 0.45);
    }
  `,
})
export class BaseLoadingComponent {
  readonly loading = input(true);
  readonly mode = input<'spinner' | 'skeleton' | 'overlay'>('spinner');
  readonly tip = input('');
  readonly rows = input(4);
}
