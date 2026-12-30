import {
  Component,
  ChangeDetectionStrategy,
  forwardRef,
  input,
  output,
  computed,
} from '@angular/core';
import { NG_VALUE_ACCESSOR, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { BaseControlValueAccessor } from '../../utils/control-value-accessor.base';
import { BaseSelectMode, BaseSelectOption } from './base-select.types';

@Component({
  selector: 'app-base-select',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, FormsModule, NzSelectModule],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => BaseSelectComponent),
      multi: true,
    },
  ],
  templateUrl: './base-select.component.html',
  styleUrl: './base-select.component.scss',
})
export class BaseSelectComponent extends BaseControlValueAccessor<unknown> {
  readonly options = input<BaseSelectOption[]>([]);
  readonly placeholder = input('Vui lòng chọn');
  readonly mode = input<BaseSelectMode>('default');
  readonly size = input<'large' | 'small' | 'default'>('default');
  readonly allowClear = input(true);
  readonly showSearch = input(true);
  readonly loading = input(false);
  readonly maxTagCount = input(3);
  readonly serverSearch = input(false);

  readonly selectionChange = output<unknown>();
  readonly search = output<string>();

  readonly grouped = computed(() => {
    const opts = this.options();
    const hasGroup = opts.some((o) => !!o.group);
    if (!hasGroup) return null;
    const map = new Map<string, BaseSelectOption[]>();
    for (const o of opts) {
      const g = o.group || 'Khác';
      if (!map.has(g)) map.set(g, []);
      map.get(g)!.push(o);
    }
    return Array.from(map.entries()).map(([label, children]) => ({ label, children }));
  });

  onModelChange(val: unknown): void {
    this.emitValue(val);
    this.selectionChange.emit(val);
  }

  onSearch(term: string): void {
    if (this.serverSearch()) {
      this.search.emit(term);
    }
  }

  onBlur(): void {
    this.markTouched();
  }
}
