import { TemplateRef } from '@angular/core';

export type BaseTableSortOrder = 'ascend' | 'descend' | null;

export interface BaseTableColumn<T = unknown> {
  /** Unique key — used for data index & track */
  key: string;
  /** Header title */
  title: string;
  /** Property path on row, e.g. 'user.name' */
  dataIndex?: string;
  /** Initial width (px number or css string) */
  width?: string | number;
  /** Minimum width when resizing (px). Default 60 */
  minWidth?: number;
  /** Maximum width when resizing (px). Default 800 */
  maxWidth?: number;
  /** Allow drag-resize this column. Default inherits table.resizable */
  resizable?: boolean;
  /**
   * Allow hide/show in column settings. Default true.
   * Set false for critical columns (e.g. actions).
   */
  hideable?: boolean;
  /**
   * Allow reorder in column settings. Default true.
   */
  reorderable?: boolean;
  align?: 'left' | 'center' | 'right';
  fixed?: 'left' | 'right';
  sortable?: boolean;
  ellipsis?: boolean;
  /** Custom cell template */
  cellTemplate?: TemplateRef<{ $implicit: T; row: T; index: number; column: BaseTableColumn<T> }>;
  /** Render plain text via function */
  render?: (row: T, index: number) => string | number | null | undefined;
  /** Initial visibility. Default true */
  visible?: boolean;
  className?: string;
}

export interface BaseTablePageEvent {
  pageIndex: number;
  pageSize: number;
}

export interface BaseTableSortEvent {
  key: string;
  order: BaseTableSortOrder;
}

export interface BaseTableColumnWidthEvent {
  key: string;
  width: number;
  widths: Record<string, number>;
}

/** Full column settings snapshot (order + visibility + widths) */
export interface BaseTableColumnSettings {
  order: string[];
  visibility: Record<string, boolean>;
  widths: Record<string, number>;
}

export type BaseTableSelectionMode = 'single' | 'multiple';

export type {
  FilterFieldConfig,
  FilterFieldType,
  FilterFieldValue,
  FilterValues,
  FilterApplyEvent,
  FilterResetEvent,
  FilterNumberRangeValue,
} from '../base-filter/base-filter.types';
