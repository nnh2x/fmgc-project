import {
  Component,
  ChangeDetectionStrategy,
  effect,
  input,
  output,
  model,
  signal,
  computed,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzDrawerModule } from 'ng-zorro-antd/drawer';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';

const DEFAULT_MIN = 320;
const DEFAULT_MAX_RATIO = 0.92;
const STORAGE_PREFIX = 'drawer-width:';

@Component({
  selector: 'app-base-drawer',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzDrawerModule, NzTooltipModule],
  template: `
    <nz-drawer
      [nzVisible]="open()"
      [nzTitle]="titleTpl"
      [nzExtra]="resizable() ? extraTpl : undefined"
      [nzPlacement]="placement()"
      [nzWidth]="effectiveWidth()"
      [nzClosable]="closable()"
      [nzMaskClosable]="maskClosable() && !resizing()"
      [nzBodyStyle]="{ position: 'relative', overflow: 'auto' }"
      (nzOnClose)="onClose()"
    >
      <ng-template #titleTpl>
        <div class="bd-title">
          <span class="bd-title__text">{{ title() }}</span>
        </div>
      </ng-template>

      <ng-template #extraTpl>
        <div class="bd-extra" (click)="$event.stopPropagation()">
          <span class="bd-extra__size" nz-tooltip nzTooltipTitle="Kéo mép trái/phải drawer để đổi độ rộng">
            {{ effectiveWidth() }}px
          </span>
          <button type="button" class="bd-preset" (click)="setWidthPreset(0.35)" title="Hẹp ~35%">S</button>
          <button type="button" class="bd-preset" (click)="setWidthPreset(0.5)" title="Vừa ~50%">M</button>
          <button type="button" class="bd-preset" (click)="setWidthPreset(0.72)" title="Rộng ~72%">L</button>
          <button type="button" class="bd-preset bd-preset--reset" (click)="resetWidth()" title="Reset">↺</button>
        </div>
      </ng-template>

      <ng-container *nzDrawerContent>
        @if (resizable() && (placement() === 'right' || placement() === 'left')) {
          <div
            class="bd-resize-handle"
            [class.bd-resize-handle--left]="placement() === 'right'"
            [class.bd-resize-handle--right]="placement() === 'left'"
            [class.bd-resize-handle--active]="resizing()"
            (pointerdown)="onResizeStart($event)"
            role="separator"
            aria-orientation="vertical"
            [attr.aria-valuenow]="effectiveWidth()"
            [attr.aria-valuemin]="minWidth()"
            [attr.aria-valuemax]="maxWidthPx()"
            tabindex="0"
            (keydown)="onResizeKey($event)"
            title="Kéo để đổi độ rộng drawer"
          >
            <span class="bd-resize-handle__grip"></span>
          </div>
        }
        <div class="bd-body" [class.bd-body--resizing]="resizing()">
          <ng-content />
        </div>
      </ng-container>

      @if (showFooter()) {
        <ng-container *nzDrawerFooter>
          <ng-content select="[footer]" />
        </ng-container>
      }
    </nz-drawer>
  `,
  styles: [
    `
      .bd-title {
        display: flex;
        align-items: center;
        min-width: 0;
      }
      .bd-title__text {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
      }
      .bd-extra {
        display: inline-flex;
        align-items: center;
        gap: 4px;
        margin-right: 4px;
      }
      .bd-extra__size {
        font-size: 11px;
        font-weight: 500;
        color: #8c8c8c;
        font-variant-numeric: tabular-nums;
        background: rgba(0, 0, 0, 0.04);
        border-radius: 4px;
        padding: 2px 6px;
        cursor: help;
        user-select: none;
      }
      .bd-preset {
        border: 1px solid #d9d9d9;
        background: #fff;
        border-radius: 4px;
        min-width: 26px;
        height: 24px;
        padding: 0 6px;
        font-size: 11px;
        font-weight: 600;
        color: #595959;
        cursor: pointer;
        line-height: 1;
      }
      .bd-preset:hover {
        border-color: #1677ff;
        color: #1677ff;
      }
      .bd-preset--reset {
        font-size: 13px;
      }
      .bd-body {
        min-height: 40px;
      }
      .bd-body--resizing {
        pointer-events: none;
        user-select: none;
      }
      .bd-resize-handle {
        position: absolute;
        top: 0;
        bottom: 0;
        width: 10px;
        z-index: 20;
        cursor: col-resize;
        display: flex;
        align-items: center;
        justify-content: center;
        touch-action: none;
      }
      .bd-resize-handle--left {
        left: 0;
      }
      .bd-resize-handle--right {
        right: 0;
      }
      .bd-resize-handle:hover .bd-resize-handle__grip,
      .bd-resize-handle:focus-visible .bd-resize-handle__grip,
      .bd-resize-handle--active .bd-resize-handle__grip {
        background: #1677ff;
        opacity: 1;
        height: 64px;
      }
      .bd-resize-handle__grip {
        width: 3px;
        height: 40px;
        border-radius: 2px;
        background: rgba(0, 0, 0, 0.18);
        opacity: 0.75;
        transition:
          background 0.15s,
          opacity 0.15s,
          height 0.15s;
        pointer-events: none;
      }
      :host ::ng-deep .ant-drawer-body {
        position: relative;
      }
      :host ::ng-deep .ant-drawer-header-title {
        flex: 1;
        min-width: 0;
      }
    `,
  ],
})
export class BaseDrawerComponent {
  readonly open = model(false);
  readonly title = input('');
  readonly placement = input<'left' | 'right' | 'top' | 'bottom'>('right');
  /** Initial / default width (px or css %). */
  readonly width = input<number | string>(420);
  readonly closable = input(true);
  readonly maskClosable = input(true);
  readonly showFooter = input(false);
  /** Drag + preset resize (default on). */
  readonly resizable = input(true);
  readonly minWidth = input(DEFAULT_MIN);
  readonly maxWidth = input<number | null>(null);
  /** localStorage key; default from title. */
  readonly widthStorageKey = input<string | null>(null);

  readonly closed = output<void>();
  readonly widthChange = output<number>();

  readonly resizing = signal(false);
  private readonly userWidth = signal<number | null>(null);
  private dragStartX = 0;
  private dragStartW = 0;
  private pointerId: number | null = null;
  private onMove: ((e: PointerEvent) => void) | null = null;
  private onUp: ((e: PointerEvent) => void) | null = null;

  readonly maxWidthPx = computed(() => {
    const custom = this.maxWidth();
    if (custom != null && custom > 0) return custom;
    if (typeof window === 'undefined') return 1200;
    return Math.floor(window.innerWidth * DEFAULT_MAX_RATIO);
  });

  readonly defaultWidthPx = computed(() => this.parseWidth(this.width()));

  readonly effectiveWidth = computed(() => {
    const u = this.userWidth();
    return this.clamp(u ?? this.defaultWidthPx());
  });

  constructor() {
    effect(() => {
      if (!this.open()) return;
      const key = this.storageKey();
      if (!key || this.userWidth() != null) return;
      try {
        const raw = localStorage.getItem(STORAGE_PREFIX + key);
        if (!raw) return;
        const n = Number(raw);
        if (Number.isFinite(n) && n >= this.minWidth()) {
          this.userWidth.set(this.clamp(n));
        }
      } catch {
        /* ignore */
      }
    });
  }

  onClose(): void {
    this.teardownDrag();
    this.open.set(false);
    this.closed.emit();
  }

  setWidthPreset(ratio: number): void {
    if (typeof window === 'undefined') return;
    this.applyWidth(Math.floor(window.innerWidth * ratio));
  }

  resetWidth(): void {
    this.userWidth.set(null);
    const key = this.storageKey();
    if (key) {
      try {
        localStorage.removeItem(STORAGE_PREFIX + key);
      } catch {
        /* ignore */
      }
    }
    this.widthChange.emit(this.defaultWidthPx());
  }

  onResizeStart(ev: PointerEvent): void {
    if (!this.resizable()) return;
    if (ev.button != null && ev.button !== 0) return;
    ev.preventDefault();
    ev.stopPropagation();

    const target = ev.currentTarget as HTMLElement;
    this.pointerId = ev.pointerId;
    try {
      target.setPointerCapture(ev.pointerId);
    } catch {
      /* ignore */
    }

    this.resizing.set(true);
    this.dragStartX = ev.clientX;
    this.dragStartW = this.effectiveWidth();
    document.body.style.cursor = 'col-resize';
    document.body.style.userSelect = 'none';

    this.onMove = (e: PointerEvent) => {
      if (this.pointerId != null && e.pointerId !== this.pointerId) return;
      this.onResizeMove(e);
    };
    this.onUp = (e: PointerEvent) => {
      if (this.pointerId != null && e.pointerId !== this.pointerId) return;
      try {
        target.releasePointerCapture(e.pointerId);
      } catch {
        /* ignore */
      }
      this.onResizeEnd();
    };

    window.addEventListener('pointermove', this.onMove);
    window.addEventListener('pointerup', this.onUp);
    window.addEventListener('pointercancel', this.onUp);
  }

  onResizeKey(ev: KeyboardEvent): void {
    if (!this.resizable()) return;
    const step = ev.shiftKey ? 40 : 16;
    if (ev.key === 'ArrowLeft') {
      ev.preventDefault();
      this.applyWidth(this.effectiveWidth() + (this.placement() === 'right' ? step : -step));
    } else if (ev.key === 'ArrowRight') {
      ev.preventDefault();
      this.applyWidth(this.effectiveWidth() + (this.placement() === 'right' ? -step : step));
    } else if (ev.key === 'Home') {
      ev.preventDefault();
      this.applyWidth(this.minWidth());
    } else if (ev.key === 'End') {
      ev.preventDefault();
      this.applyWidth(this.maxWidthPx());
    }
  }

  private onResizeMove(ev: PointerEvent): void {
    if (!this.resizing()) return;
    const dx = ev.clientX - this.dragStartX;
    // right drawer: handle on left → drag left widens
    const delta = this.placement() === 'right' ? -dx : dx;
    this.applyWidth(this.dragStartW + delta, false);
  }

  private onResizeEnd(): void {
    if (!this.resizing()) return;
    this.teardownDrag();
    this.persist(this.effectiveWidth());
    this.widthChange.emit(this.effectiveWidth());
  }

  private teardownDrag(): void {
    this.resizing.set(false);
    this.pointerId = null;
    document.body.style.cursor = '';
    document.body.style.userSelect = '';
    if (this.onMove) window.removeEventListener('pointermove', this.onMove);
    if (this.onUp) {
      window.removeEventListener('pointerup', this.onUp);
      window.removeEventListener('pointercancel', this.onUp);
    }
    this.onMove = null;
    this.onUp = null;
  }

  private applyWidth(px: number, persist = true): void {
    const w = this.clamp(Math.round(px));
    this.userWidth.set(w);
    if (persist) {
      this.persist(w);
      this.widthChange.emit(w);
    }
  }

  private persist(w: number): void {
    const key = this.storageKey();
    if (!key) return;
    try {
      localStorage.setItem(STORAGE_PREFIX + key, String(w));
    } catch {
      /* ignore */
    }
  }

  private storageKey(): string | null {
    const explicit = this.widthStorageKey();
    if (explicit) return explicit;
    const t = (this.title() || '').trim();
    return t ? t.toLowerCase().replace(/\s+/g, '-').slice(0, 64) : 'default';
  }

  private parseWidth(w: number | string): number {
    if (typeof w === 'number' && Number.isFinite(w)) return w;
    const s = String(w).trim();
    if (s.endsWith('%') && typeof window !== 'undefined') {
      const pct = Number(s.slice(0, -1));
      if (Number.isFinite(pct)) return Math.floor((window.innerWidth * pct) / 100);
    }
    const n = parseInt(s, 10);
    return Number.isFinite(n) ? n : 420;
  }

  private clamp(w: number): number {
    return Math.min(this.maxWidthPx(), Math.max(this.minWidth(), w));
  }
}
