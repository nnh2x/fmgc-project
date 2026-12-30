import { TemplateRef } from '@angular/core';
import { BaseSelectOption } from '../base-select/base-select.types';

/** Supported filter control types rendered by SharedFilterPanel */
export type FilterFieldType =
  | 'text'
  | 'select'
  | 'multi-select'
  | 'date'
  | 'date-range'
  | 'number'
  | 'number-range'
  | 'status'
  | 'custom';

export interface FilterNumberRangeValue {
  min?: number | null;
  max?: number | null;
}

export type FilterFieldValue =
  | string
  | number
  | boolean
  | Date
  | string[]
  | number[]
  | Date[]
  | FilterNumberRangeValue
  | null
  | undefined;

/** Declarative field config — owned by feature, rendered by shared panel */
export interface FilterFieldConfig {
  /** Unique key — maps to filter model property */
  key: string;
  label: string;
  type: FilterFieldType;
  placeholder?: string;
  /** Placeholder pair for range controls [from, to] */
  placeholders?: [string, string];
  options?: BaseSelectOption[];
  /** Span columns in filter grid (1–4). Default 1 */
  colSpan?: 1 | 2 | 3 | 4;
  /** Allow clear. Default true */
  allowClear?: boolean;
  disabled?: boolean;
  /** Auto-apply on change (skip Apply button for this field). Default false */
  autoApply?: boolean;
  /** Custom cell template when type = custom */
  customTemplate?: TemplateRef<{
    $implicit: FilterFieldValue;
    field: FilterFieldConfig;
    value: FilterFieldValue;
    setValue: (v: FilterFieldValue) => void;
  }>;
  /** Optional default when panel resets */
  defaultValue?: FilterFieldValue;
}

/** Snapshot of all filter values keyed by field.key */
export type FilterValues = Record<string, FilterFieldValue>;

export interface FilterApplyEvent {
  values: FilterValues;
  /** Count of fields that currently have a non-empty value */
  activeCount: number;
}

export interface FilterResetEvent {
  values: FilterValues;
}

/** Utility: count active (non-empty) filter values */
export function countActiveFilters(values: FilterValues, fields?: FilterFieldConfig[]): number {
  const keys = fields?.map((f) => f.key) ?? Object.keys(values);
  let count = 0;
  for (const key of keys) {
    if (isFilterValueActive(values[key])) count += 1;
  }
  return count;
}

export function isFilterValueActive(value: FilterFieldValue): boolean {
  if (value == null) return false;
  if (typeof value === 'string') return value.trim().length > 0;
  if (typeof value === 'number') return Number.isFinite(value);
  if (typeof value === 'boolean') return true;
  if (value instanceof Date) return !Number.isNaN(value.getTime());
  if (Array.isArray(value)) {
    return value.length > 0 && value.some((v) => v != null && v !== '');
  }
  if (typeof value === 'object' && ('min' in value || 'max' in value)) {
    const range = value as FilterNumberRangeValue;
    return range.min != null || range.max != null;
  }
  return false;
}

/** Build empty values map from field configs */
export function emptyFilterValues(fields: FilterFieldConfig[]): FilterValues {
  const values: FilterValues = {};
  for (const field of fields) {
    values[field.key] =
      field.defaultValue !== undefined ? cloneFilterValue(field.defaultValue) : null;
  }
  return values;
}

export function cloneFilterValue(value: FilterFieldValue): FilterFieldValue {
  if (value == null) return value;
  if (Array.isArray(value)) return [...value] as FilterFieldValue;
  if (value instanceof Date) return new Date(value.getTime());
  if (typeof value === 'object') return { ...(value as FilterNumberRangeValue) };
  return value;
}

export function cloneFilterValues(values: FilterValues): FilterValues {
  const next: FilterValues = {};
  for (const [k, v] of Object.entries(values)) {
    next[k] = cloneFilterValue(v);
  }
  return next;
}
