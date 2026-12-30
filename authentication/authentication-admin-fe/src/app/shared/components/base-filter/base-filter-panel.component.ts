import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  input,
  model,
  output,
  signal,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';

import {
  cloneFilterValues,
  countActiveFilters,
  emptyFilterValues,
  FilterApplyEvent,
  FilterFieldConfig,
  FilterFieldValue,
  FilterNumberRangeValue,
  FilterResetEvent,
  FilterValues,
  isFilterValueActive,
} from './base-filter.types';

@Component({
  selector: 'app-base-filter-panel',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    NzInputModule,
    NzSelectModule,
    NzDatePickerModule,
    NzInputNumberModule,
    NzButtonModule,
    NzIconModule,
  ],
  templateUrl: './base-filter-panel.component.html',
  styleUrl: './base-filter-panel.component.scss',
})
export class BaseFilterPanelComponent {
  /** Field definitions from feature */
  readonly fields = input<FilterFieldConfig[]>([]);
  /** Applied values from feature store (source of truth after Apply) */
  readonly values = input<FilterValues>({});
  /** Whether panel is expanded */
  readonly open = model(false);
  /** Show action bar (Reset / Apply). Default true */
  readonly showActions = input(true);
  /** Primary apply label */
  readonly applyLabel = input('Áp dụng');
  readonly resetLabel = input('Đặt lại');
  readonly closeLabel = input('Đóng');

  readonly apply = output<FilterApplyEvent>();
  readonly reset = output<FilterResetEvent>();
  readonly closed = output<void>();
  readonly draftChange = output<FilterValues>();

  /** Local draft — edited until Apply */
  readonly draft = signal<FilterValues>({});

  readonly activeCount = computed(() => countActiveFilters(this.draft(), this.fields()));

  private seededOpen = false;

  constructor() {
    effect(() => {
      const fields = this.fields();
      const applied = this.values();
      const isOpen = this.open();

      if (isOpen) {
        // Seed draft once when opening; keep user edits until apply/reset/close
        if (!this.seededOpen) {
          this.draft.set(this.mergeDraft(fields, applied));
          this.seededOpen = true;
        }
      } else {
        this.seededOpen = false;
        // Keep draft when closed (do not wipe) — re-sync from applied for next open baseline
        this.draft.set(this.mergeDraft(fields, applied));
      }
    });
  }

  private mergeDraft(fields: FilterFieldConfig[], applied: FilterValues): FilterValues {
    const base = emptyFilterValues(fields);
    return cloneFilterValues({ ...base, ...applied });
  }

  getValue(key: string): FilterFieldValue {
    return this.draft()[key] ?? null;
  }

  setValue(key: string, value: FilterFieldValue, field?: FilterFieldConfig): void {
    this.draft.update((d) => ({ ...d, [key]: value }));
    this.draftChange.emit(cloneFilterValues(this.draft()));

    const cfg = field ?? this.fields().find((f) => f.key === key);
    if (cfg?.autoApply) {
      this.onApply();
    }
  }

  setRangeMin(key: string, min: number | null): void {
    const current = (this.getValue(key) as FilterNumberRangeValue | null) ?? {};
    this.setValue(key, { ...current, min });
  }

  setRangeMax(key: string, max: number | null): void {
    const current = (this.getValue(key) as FilterNumberRangeValue | null) ?? {};
    this.setValue(key, { ...current, max });
  }

  rangeMin(key: string): number | null {
    const v = this.getValue(key) as FilterNumberRangeValue | null;
    return v?.min ?? null;
  }

  rangeMax(key: string): number | null {
    const v = this.getValue(key) as FilterNumberRangeValue | null;
    return v?.max ?? null;
  }

  colClass(field: FilterFieldConfig): string {
    const span = field.colSpan ?? 1;
    return `sui-filter__cell sui-filter__cell--span-${span}`;
  }

  isActive(key: string): boolean {
    return isFilterValueActive(this.getValue(key));
  }

  onApply(): void {
    const values = cloneFilterValues(this.draft());
    this.apply.emit({
      values,
      activeCount: countActiveFilters(values, this.fields()),
    });
  }

  onReset(): void {
    const values = emptyFilterValues(this.fields());
    this.draft.set(values);
    this.reset.emit({ values });
    this.apply.emit({
      values,
      activeCount: 0,
    });
  }

  onClose(): void {
    // Keep draft as-is (do not clear) — per requirements
    this.open.set(false);
    this.closed.emit();
  }

  trackField(_index: number, field: FilterFieldConfig): string {
    return field.key;
  }
}
