import {
  Component,
  ChangeDetectionStrategy,
  input,
  output,
  computed,
  contentChild,
  TemplateRef,
  signal,
  effect,
  ElementRef,
  viewChild,
  afterNextRender,
  OnDestroy,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzDropdownModule } from 'ng-zorro-antd/dropdown';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzPaginationModule } from 'ng-zorro-antd/pagination';
import { NzBadgeModule } from 'ng-zorro-antd/badge';
import {
  BaseTableColumn,
  BaseTableColumnSettings,
  BaseTableColumnWidthEvent,
  BaseTablePageEvent,
  BaseTableSelectionMode,
  BaseTableSortEvent,
  BaseTableSortOrder,
} from './base-table.types';
import {
  BaseFilterPanelComponent,
} from '../base-filter/base-filter-panel.component';
import {
  countActiveFilters,
  FilterApplyEvent,
  FilterFieldConfig,
  FilterResetEvent,
  FilterValues,
} from '../base-filter/base-filter.types';

const DEFAULT_COL_WIDTH = 140;
const DEFAULT_MIN_WIDTH = 60;
const DEFAULT_MAX_WIDTH = 800;
const CHECKBOX_COL_WIDTH = 48;

interface SettingsRow {
  key: string;
  title: string;
  visible: boolean;
  width: number;
  hideable: boolean;
  reorderable: boolean;
  minWidth: number;
  maxWidth: number;
}

@Component({
  selector: 'app-base-table',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    NzTableModule,
    NzEmptyModule,
    NzSpinModule,
    NzCheckboxModule,
    NzDropdownModule,
    NzButtonModule,
    NzIconModule,
    NzInputNumberModule,
    NzInputModule,
    NzTooltipModule,
    NzDividerModule,
    NzPaginationModule,
    NzBadgeModule,
    BaseFilterPanelComponent,
  ],
  templateUrl: './base-table.component.html',
  styleUrl: './base-table.component.scss',
})
export class BaseTableComponent<T extends object = Record<string, unknown>>
  implements OnDestroy
{
  readonly columns = input.required<BaseTableColumn<T>[]>();
  readonly data = input<T[]>([]);
  readonly loading = input(false);
  readonly pageIndex = input(1);
  readonly pageSize = input(10);
  readonly total = input(0);
  readonly bordered = input(true);
  readonly size = input<'small' | 'middle'>('middle');
  readonly showPagination = input(true);
  readonly showSizeChanger = input(true);
  readonly frontPagination = input(false);
  readonly selectable = input(false);
  readonly selectionMode = input<BaseTableSelectionMode>('multiple');
  readonly rowKey = input<keyof T | ((row: T) => string | number)>('id' as keyof T);
  readonly scroll = input<{ x?: string | null; y?: string | null } | null>(null);
  readonly emptyText = input('Không có dữ liệu');
  readonly pageSizeOptions = input<number[]>([10, 20, 50, 100]);
  readonly showTotal = input(true);
  /** Drag header edge to resize */
  readonly resizable = input(true);
  /** Show column settings panel (order / visibility / width) */
  readonly columnSettings = input(true);
  /**
   * Smart height:
   * - few rows → natural height (no empty stretch)
   * - many rows → body scrolls within available viewport
   * Set false to always use natural height.
   */
  readonly autoHeight = input(true);
  /** Max body scroll height (px). 0 = measure from viewport */
  readonly maxBodyHeight = input(0);
  /** Optional toolbar title / record count label */
  readonly tableTitle = input('');
  /** Show quick search box on toolbar. Default false */
  readonly showSearch = input(false);
  /** Search placeholder */
  readonly searchPlaceholder = input('Tìm kiếm...');
  /** External applied search text (feature store) — string only */
  readonly searchValue = input<string>('');
  /**
   * Collapsible filter panel fields.
   * Empty / omitted → filter UI hidden entirely.
   */
  readonly filterFields = input<FilterFieldConfig[]>([]);
  /** Applied filter values from feature store */
  readonly filterValues = input<FilterValues>({});
  /** Show built-in refresh button */
  readonly showRefresh = input(true);
  /** Persist settings (order+visibility+widths) */
  readonly settingsStorageKey = input<string | null>(null);
  /** @deprecated use settingsStorageKey */
  readonly widthStorageKey = input<string | null>(null);

  private readonly bodyHost = viewChild<ElementRef<HTMLElement>>('tableBodyHost');
  private resizeObserver: ResizeObserver | null = null;
  readonly bodyScrollY = signal<string | null>(null);

  /** Internal pagination state (synced from inputs) */
  readonly innerPageIndex = signal(1);
  readonly innerPageSize = signal(10);

  readonly actionsHeader = contentChild<TemplateRef<unknown>>('actionsHeader');

  readonly pageChange = output<BaseTablePageEvent>();
  readonly pageSizeChange = output<number>();
  readonly sortChange = output<BaseTableSortEvent>();
  readonly selectionChange = output<T[]>();
  readonly rowClick = output<T>();
  readonly refresh = output<void>();
  readonly columnWidthChange = output<BaseTableColumnWidthEvent>();
  readonly columnSettingsChange = output<BaseTableColumnSettings>();
  /** Emitted when user clicks Search or presses Enter in toolbar search */
  readonly searchChange = output<string>();
  /** Emitted when filter Apply is clicked */
  readonly filterApply = output<FilterApplyEvent>();
  /** Emitted when filter Reset is clicked (also fires filterApply with empty) */
  readonly filterReset = output<FilterResetEvent>();

  readonly checkedKeys = signal<Set<string | number>>(new Set());
  readonly selectedRows = signal<T[]>([]);
  readonly columnWidths = signal<Record<string, number>>({});
  readonly columnOrder = signal<string[]>([]);
  readonly columnVisibility = signal<Record<string, boolean>>({});
  readonly settingsOpen = signal(false);
  readonly dragOverKey = signal<string | null>(null);
  /** Filter panel open state — default collapsed */
  readonly filterOpen = signal(false);
  /** Local draft text while typing (never bind objects) */
  readonly searchText = signal('');

  readonly hasFilterPanel = computed(() => this.filterFields().length > 0);
  readonly activeFilterCount = computed(() =>
    countActiveFilters(this.filterValues(), this.filterFields())
  );

  /** Data shown in table (client slice when frontPagination) */
  readonly viewData = computed(() => {
    const rows = this.data();
    if (!this.frontPagination()) return rows;
    const page = this.innerPageIndex();
    const size = this.innerPageSize();
    const start = (page - 1) * size;
    return rows.slice(start, start + size);
  });

  readonly paginationTotal = computed(() =>
    this.frontPagination() ? this.data().length : this.total()
  );

  private dragKey: string | null = null;
  private resizing: {
    key: string;
    startX: number;
    startWidth: number;
    min: number;
    max: number;
  } | null = null;

  private onMouseMove = (e: MouseEvent): void => this.handleResizeMove(e);
  private onMouseUp = (): void => this.handleResizeEnd();

  /** Columns after order + visibility filters */
  readonly displayColumns = computed(() => {
    const cols = this.columns();
    const order = this.columnOrder();
    const visibility = this.columnVisibility();
    const byKey = new Map(cols.map((c) => [c.key, c]));

    const ordered: BaseTableColumn<T>[] = [];
    const seen = new Set<string>();

    for (const key of order) {
      const col = byKey.get(key);
      if (!col) continue;
      seen.add(key);
      const visible = visibility[key] ?? col.visible !== false;
      if (visible) ordered.push(col);
    }
    // append any new columns not in order yet
    for (const col of cols) {
      if (seen.has(col.key)) continue;
      const visible = visibility[col.key] ?? col.visible !== false;
      if (visible) ordered.push(col);
    }
    return ordered;
  });

  /** Rows for settings panel (all columns in current order) */
  readonly settingsRows = computed((): SettingsRow[] => {
    const cols = this.columns();
    const order = this.columnOrder();
    const visibility = this.columnVisibility();
    const widths = this.columnWidths();
    const byKey = new Map(cols.map((c) => [c.key, c]));
    const keys = order.length ? order : cols.map((c) => c.key);

    // ensure all columns appear
    const allKeys = [...keys];
    for (const c of cols) {
      if (!allKeys.includes(c.key)) allKeys.push(c.key);
    }

    return allKeys
      .map((key) => {
        const col = byKey.get(key);
        if (!col) return null;
        return {
          key: col.key,
          title: col.title,
          visible: visibility[col.key] ?? col.visible !== false,
          width: widths[col.key] ?? this.parseWidth(col.width) ?? DEFAULT_COL_WIDTH,
          hideable: col.hideable !== false,
          reorderable: col.reorderable !== false,
          minWidth: col.minWidth ?? DEFAULT_MIN_WIDTH,
          maxWidth: col.maxWidth ?? DEFAULT_MAX_WIDTH,
        } satisfies SettingsRow;
      })
      .filter((r): r is SettingsRow => r != null);
  });

  readonly effectiveScroll = computed(() => {
    const user = this.scroll();
    const x =
      user?.x ??
      (this.resizable() || this.columnSettings()
        ? `${Math.max(this.totalTableWidth(), 600)}px`
        : undefined);
    const y = user?.y ?? (this.autoHeight() ? this.bodyScrollY() : null) ?? undefined;

    if (!x && !y) return {};
    return {
      ...(x ? { x } : {}),
      ...(y ? { y } : {}),
    };
  });

  readonly totalTableWidth = computed(() => {
    const cols = this.displayColumns();
    const widths = this.columnWidths();
    let sum = this.selectable() ? CHECKBOX_COL_WIDTH : 0;
    for (const col of cols) {
      sum += widths[col.key] ?? this.parseWidth(col.width) ?? DEFAULT_COL_WIDTH;
    }
    return sum;
  });

  /** Selection scope = current view page (better UX with front pagination). */
  readonly allChecked = computed(() => {
    const rows = this.viewData();
    if (!rows.length) return false;
    return rows.every((r) => this.checkedKeys().has(this.resolveKey(r)));
  });

  readonly indeterminate = computed(() => {
    const keys = this.checkedKeys();
    if (!keys.size) return false;
    const rows = this.viewData();
    const selectedCount = rows.filter((r) => keys.has(this.resolveKey(r))).length;
    return selectedCount > 0 && selectedCount < rows.length;
  });

  readonly visibleCount = computed(
    () => this.settingsRows().filter((r) => r.visible).length
  );

  constructor() {
    afterNextRender(() => {
      this.setupBodyResizeObserver();
    });

    // sync external search value → local draft (string-safe)
    effect(() => {
      const incoming = this.searchValue();
      this.searchText.set(typeof incoming === 'string' ? incoming : '');
    });

    // sync pagination inputs → internal state
    effect(() => {
      this.innerPageIndex.set(this.pageIndex());
      this.innerPageSize.set(this.pageSize());
    });

    effect(() => {
      // re-measure when autoHeight / data / columns change
      this.autoHeight();
      this.data();
      this.displayColumns();
      this.innerPageIndex();
      this.innerPageSize();
      queueMicrotask(() => this.measureBodyHeight());
    });

    effect(() => {
      const cols = this.columns();
      if (!cols.length) return;

      const storageKey = this.resolveStorageKey();
      const stored = storageKey ? this.loadSettings(storageKey) : null;

      // Order
      this.columnOrder.update((prev) => {
        if (prev.length) {
          // merge new keys
          const next = [...prev];
          for (const c of cols) {
            if (!next.includes(c.key)) next.push(c.key);
          }
          return next.filter((k) => cols.some((c) => c.key === k));
        }
        if (stored?.order?.length) {
          const order = stored.order.filter((k) => cols.some((c) => c.key === k));
          for (const c of cols) {
            if (!order.includes(c.key)) order.push(c.key);
          }
          return order;
        }
        return cols.map((c) => c.key);
      });

      // Visibility
      this.columnVisibility.update((prev) => {
        const next = { ...prev };
        let changed = false;
        for (const c of cols) {
          if (next[c.key] != null) continue;
          changed = true;
          if (stored?.visibility?.[c.key] != null) {
            next[c.key] = stored.visibility[c.key];
          } else {
            next[c.key] = c.visible !== false;
          }
        }
        return changed ? next : prev;
      });

      // Widths
      this.columnWidths.update((prev) => {
        const next = { ...prev };
        let changed = false;
        for (const c of cols) {
          if (next[c.key] != null) continue;
          changed = true;
          if (stored?.widths?.[c.key] != null) {
            next[c.key] = stored.widths[c.key];
          } else {
            next[c.key] = this.parseWidth(c.width) ?? DEFAULT_COL_WIDTH;
          }
        }
        return changed ? next : prev;
      });
    });
  }

  // ---------- helpers ----------

  resolveKey(row: T): string | number {
    const rk = this.rowKey();
    if (typeof rk === 'function') return rk(row);
    const record = row as Record<string, unknown>;
    const val = record[rk as string];
    if (typeof val === 'string' || typeof val === 'number') return val;
    return JSON.stringify(row);
  }

  getCellValue(row: T, col: BaseTableColumn<T>): unknown {
    if (col.render) return col.render(row, 0);
    const record = row as Record<string, unknown>;
    if (!col.dataIndex) return record[col.key];
    return this.getByPath(record, col.dataIndex);
  }

  onSortOrderChange(key: string, order: string | null): void {
    const normalized: BaseTableSortOrder =
      order === 'ascend' || order === 'descend' ? order : null;
    this.sortChange.emit({ key, order: normalized });
  }

  onWidthInput(key: string, width: number | string | null): void {
    const numeric =
      typeof width === 'number' ? width : width == null ? null : Number(width);
    if (numeric == null || !Number.isFinite(numeric)) return;
    const row = this.settingsRows().find((r) => r.key === key);
    const min = row?.minWidth ?? DEFAULT_MIN_WIDTH;
    const max = row?.maxWidth ?? DEFAULT_MAX_WIDTH;
    const next = Math.min(max, Math.max(min, Math.round(numeric)));
    this.columnWidths.update((w) => ({ ...w, [key]: next }));
    this.columnWidthChange.emit({
      key,
      width: next,
      widths: { ...this.columnWidths() },
    });
    this.persistAndEmit();
  }

  private getByPath(obj: Record<string, unknown>, path: string): unknown {
    return path.split('.').reduce<unknown>((acc, key) => {
      if (acc && typeof acc === 'object') {
        return (acc as Record<string, unknown>)[key];
      }
      return undefined;
    }, obj);
  }

  parseWidth(width?: string | number): number | null {
    if (width == null) return null;
    if (typeof width === 'number') return width;
    const n = parseInt(width, 10);
    return Number.isFinite(n) ? n : null;
  }

  colWidthPx(col: BaseTableColumn<T>): string {
    const w =
      this.columnWidths()[col.key] ?? this.parseWidth(col.width) ?? DEFAULT_COL_WIDTH;
    return `${w}px`;
  }

  isColResizable(col: BaseTableColumn<T>): boolean {
    if (!this.resizable()) return false;
    if (col.resizable === false) return false;
    return true;
  }

  private resolveStorageKey(): string | null {
    return this.settingsStorageKey() || this.widthStorageKey();
  }

  private snapshotSettings(): BaseTableColumnSettings {
    return {
      order: [...this.columnOrder()],
      visibility: { ...this.columnVisibility() },
      widths: { ...this.columnWidths() },
    };
  }

  private persistAndEmit(): void {
    const snap = this.snapshotSettings();
    this.columnSettingsChange.emit(snap);
    const key = this.resolveStorageKey();
    if (key) {
      try {
        localStorage.setItem(key, JSON.stringify(snap));
      } catch {
        // ignore
      }
    }
  }

  private loadSettings(key: string): BaseTableColumnSettings | null {
    try {
      const raw = localStorage.getItem(key);
      if (!raw) return null;
      const parsed = JSON.parse(raw) as Partial<BaseTableColumnSettings> &
        Record<string, number>;
      // backward compat: old format was only widths map
      if (parsed && !parsed.order && !parsed.visibility && !parsed.widths) {
        return { order: [], visibility: {}, widths: parsed as Record<string, number> };
      }
      return {
        order: parsed.order ?? [],
        visibility: parsed.visibility ?? {},
        widths: parsed.widths ?? {},
      };
    } catch {
      return null;
    }
  }

  // ---------- table events ----------

  onQueryParams(params: NzTableQueryParams): void {
    const { pageIndex, pageSize, sort } = params;
    this.pageChange.emit({ pageIndex, pageSize });
    const active = sort.find((s) => s.value);
    if (active) {
      this.sortChange.emit({
        key: active.key,
        order: (active.value as BaseTableSortOrder) ?? null,
      });
    }
  }

  onPageIndexChange(pageIndex: number): void {
    this.innerPageIndex.set(pageIndex);
    this.pageChange.emit({ pageIndex, pageSize: this.innerPageSize() });
  }

  onPageSizeChange(pageSize: number): void {
    this.innerPageSize.set(pageSize);
    this.innerPageIndex.set(1);
    this.pageSizeChange.emit(pageSize);
    this.pageChange.emit({ pageIndex: 1, pageSize });
  }

  totalLabel = (total: number): string => `Tổng ${total} bản ghi`;

  onRowClick(row: T): void {
    this.rowClick.emit(row);
  }

  toggleFilterPanel(): void {
    if (!this.hasFilterPanel()) return;
    this.filterOpen.update((v) => !v);
  }

  onFilterApply(event: FilterApplyEvent): void {
    this.filterApply.emit(event);
  }

  onFilterReset(event: FilterResetEvent): void {
    this.filterReset.emit(event);
  }

  onFilterClosed(): void {
    this.filterOpen.set(false);
  }

  onSearchSubmit(): void {
    const q = this.searchText().trim();
    this.searchText.set(q);
    this.searchChange.emit(q);
  }

  onSearchClear(): void {
    this.searchText.set('');
    this.searchChange.emit('');
  }

  onSearchModelChange(value: unknown): void {
    this.searchText.set(typeof value === 'string' ? value : '');
  }

  onRefreshClick(): void {
    this.refresh.emit();
  }

  onCheckAll(checked: boolean): void {
    if (this.selectionMode() === 'single') return;
    const next = new Set(this.checkedKeys());
    const rows = this.viewData();
    if (checked) rows.forEach((r) => next.add(this.resolveKey(r)));
    else rows.forEach((r) => next.delete(this.resolveKey(r)));
    this.checkedKeys.set(next);
    this.emitSelection();
  }

  onCheckRow(row: T, checked: boolean): void {
    const key = this.resolveKey(row);
    if (this.selectionMode() === 'single') {
      this.checkedKeys.set(checked ? new Set([key]) : new Set());
    } else {
      const next = new Set(this.checkedKeys());
      if (checked) next.add(key);
      else next.delete(key);
      this.checkedKeys.set(next);
    }
    this.emitSelection();
  }

  isChecked(row: T): boolean {
    return this.checkedKeys().has(this.resolveKey(row));
  }

  private emitSelection(): void {
    const keys = this.checkedKeys();
    const selected = this.data().filter((r) => keys.has(this.resolveKey(r)));
    this.selectedRows.set(selected);
    this.selectionChange.emit(selected);
  }

  // ---------- header resize ----------

  startResize(event: MouseEvent, col: BaseTableColumn<T>): void {
    if (!this.isColResizable(col)) return;
    event.preventDefault();
    event.stopPropagation();

    const startWidth =
      this.columnWidths()[col.key] ?? this.parseWidth(col.width) ?? DEFAULT_COL_WIDTH;

    this.resizing = {
      key: col.key,
      startX: event.clientX,
      startWidth,
      min: col.minWidth ?? DEFAULT_MIN_WIDTH,
      max: col.maxWidth ?? DEFAULT_MAX_WIDTH,
    };

    document.body.classList.add('sui-col-resizing');
    document.addEventListener('mousemove', this.onMouseMove);
    document.addEventListener('mouseup', this.onMouseUp);
  }

  private handleResizeMove(event: MouseEvent): void {
    if (!this.resizing) return;
    const delta = event.clientX - this.resizing.startX;
    const next = Math.min(
      this.resizing.max,
      Math.max(this.resizing.min, this.resizing.startWidth + delta)
    );
    const key = this.resizing.key;
    this.columnWidths.update((w) => ({ ...w, [key]: next }));
  }

  private handleResizeEnd(): void {
    if (!this.resizing) return;
    const key = this.resizing.key;
    const width = this.columnWidths()[key] ?? DEFAULT_COL_WIDTH;
    const widths = { ...this.columnWidths() };
    this.columnWidthChange.emit({ key, width, widths });
    this.persistAndEmit();
    this.resizing = null;
    document.body.classList.remove('sui-col-resizing');
    document.removeEventListener('mousemove', this.onMouseMove);
    document.removeEventListener('mouseup', this.onMouseUp);
  }

  // ---------- column settings panel ----------

  toggleSettings(open?: boolean): void {
    this.settingsOpen.set(open ?? !this.settingsOpen());
  }

  onVisibilityChange(key: string, visible: boolean): void {
    const row = this.settingsRows().find((r) => r.key === key);
    if (row && !row.hideable && !visible) return;
    // keep at least 1 visible column
    if (!visible && this.visibleCount() <= 1) return;
    this.columnVisibility.update((v) => ({ ...v, [key]: visible }));
    this.persistAndEmit();
  }

  // Drag reorder in settings
  onDragStart(event: DragEvent, key: string): void {
    const row = this.settingsRows().find((r) => r.key === key);
    if (!row?.reorderable) {
      event.preventDefault();
      return;
    }
    this.dragKey = key;
    event.dataTransfer?.setData('text/plain', key);
    if (event.dataTransfer) event.dataTransfer.effectAllowed = 'move';
  }

  onDragOver(event: DragEvent, key: string): void {
    event.preventDefault();
    if (!this.dragKey || this.dragKey === key) return;
    this.dragOverKey.set(key);
  }

  onDragLeave(key: string): void {
    if (this.dragOverKey() === key) this.dragOverKey.set(null);
  }

  onDrop(event: DragEvent, targetKey: string): void {
    event.preventDefault();
    const sourceKey = this.dragKey || event.dataTransfer?.getData('text/plain');
    this.dragKey = null;
    this.dragOverKey.set(null);
    if (!sourceKey || sourceKey === targetKey) return;

    const order = [...this.columnOrder()];
    const from = order.indexOf(sourceKey);
    const to = order.indexOf(targetKey);
    if (from < 0 || to < 0) return;

    order.splice(from, 1);
    order.splice(to, 0, sourceKey);
    this.columnOrder.set(order);
    this.persistAndEmit();
  }

  onDragEnd(): void {
    this.dragKey = null;
    this.dragOverKey.set(null);
  }

  moveColumn(key: string, direction: -1 | 1): void {
    const order = [...this.columnOrder()];
    const idx = order.indexOf(key);
    if (idx < 0) return;
    const target = idx + direction;
    if (target < 0 || target >= order.length) return;

    const targetKey = order[target];
    const targetRow = this.settingsRows().find((r) => r.key === targetKey);
    const sourceRow = this.settingsRows().find((r) => r.key === key);
    if (!sourceRow?.reorderable || !targetRow?.reorderable) return;

    [order[idx], order[target]] = [order[target], order[idx]];
    this.columnOrder.set(order);
    this.persistAndEmit();
  }

  showAllColumns(): void {
    const next: Record<string, boolean> = {};
    for (const row of this.settingsRows()) {
      next[row.key] = true;
    }
    this.columnVisibility.set(next);
    this.persistAndEmit();
  }

  resetColumnSettings(): void {
    const cols = this.columns();
    this.columnOrder.set(cols.map((c) => c.key));
    const visibility: Record<string, boolean> = {};
    const widths: Record<string, number> = {};
    for (const c of cols) {
      visibility[c.key] = c.visible !== false;
      widths[c.key] = this.parseWidth(c.width) ?? DEFAULT_COL_WIDTH;
    }
    this.columnVisibility.set(visibility);
    this.columnWidths.set(widths);

    const key = this.resolveStorageKey();
    if (key) {
      try {
        localStorage.removeItem(key);
      } catch {
        // ignore
      }
    }
    this.columnSettingsChange.emit(this.snapshotSettings());
  }

  // ---------- Auto height (viewport fit) ----------

  private setupBodyResizeObserver(): void {
    const el = this.bodyHost()?.nativeElement;
    if (!el || typeof ResizeObserver === 'undefined') {
      this.measureBodyHeight();
      return;
    }
    this.resizeObserver?.disconnect();
    this.resizeObserver = new ResizeObserver(() => this.measureBodyHeight());
    this.resizeObserver.observe(el);
    // also watch window for viewport changes
    window.addEventListener('resize', this.onWinResize);
    this.measureBodyHeight();
  }

  private onWinResize = (): void => this.measureBodyHeight();

  /**
   * Fill body host height (card is full viewport via flex).
   * Prefer clientHeight after flex layout; fallback to content bottom.
   */
  private measureBodyHeight(): void {
    if (!this.autoHeight()) {
      this.bodyScrollY.set(null);
      return;
    }

    const el = this.bodyHost()?.nativeElement;
    if (!el) return;

    let available =
      this.maxBodyHeight() > 0
        ? this.maxBodyHeight()
        : Math.floor(el.clientHeight);

    // If flex not ready yet, measure to main-content bottom
    if (available < 120) {
      const rect = el.getBoundingClientRect();
      const content = document.getElementById('main-content');
      const bottom = content
        ? content.getBoundingClientRect().bottom - 20 // content pad
        : window.innerHeight - 20;
      available = Math.floor(bottom - rect.top);
    }

    if (available < 80) return;

    const y = Math.max(available - 2, 160);
    const current = this.bodyScrollY();
    const currentNum = current ? parseInt(current, 10) : 0;
    if (Math.abs(currentNum - y) > 2) {
      this.bodyScrollY.set(`${y}px`);
    }
  }

  ngOnDestroy(): void {
    this.resizeObserver?.disconnect();
    this.resizeObserver = null;
    window.removeEventListener('resize', this.onWinResize);
    document.removeEventListener('mousemove', this.onMouseMove);
    document.removeEventListener('mouseup', this.onMouseUp);
    document.body.classList.remove('sui-col-resizing');
  }
}
