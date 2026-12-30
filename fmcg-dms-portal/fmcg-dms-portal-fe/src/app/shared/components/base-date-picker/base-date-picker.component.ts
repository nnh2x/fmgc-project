import {
  Component,
  ChangeDetectionStrategy,
  forwardRef,
  input,
  output,
} from '@angular/core';
import { NG_VALUE_ACCESSOR, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { BaseControlValueAccessor } from '../../utils/control-value-accessor.base';
type PickerMode = 'date' | 'week' | 'month' | 'year';

@Component({
  selector: 'app-base-date-picker',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, FormsModule, NzDatePickerModule],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => BaseDatePickerComponent),
      multi: true,
    },
  ],
  template: `
    @if (range()) {
      <nz-range-picker
        class="sui-date"
        [nzPlaceHolder]="rangePlaceholder"
        [nzFormat]="format()"
        [nzSize]="size()"
        [nzDisabled]="disabled"
        [nzAllowClear]="allowClear()"
        [nzMode]="mode()"
        [ngModel]="value"
        (ngModelChange)="onModelChange($event)"
        style="width: 100%"
      />
    } @else {
      <nz-date-picker
        class="sui-date"
        [nzPlaceHolder]="placeholder()"
        [nzFormat]="format()"
        [nzSize]="size()"
        [nzDisabled]="disabled"
        [nzAllowClear]="allowClear()"
        [nzMode]="mode()"
        [ngModel]="value"
        (ngModelChange)="onModelChange($event)"
        style="width: 100%"
      />
    }
  `,
  styles: `
    :host { display: block; width: 100%; }
    .sui-date { width: 100%; }
  `,
})
export class BaseDatePickerComponent extends BaseControlValueAccessor<Date | Date[] | null> {
  readonly placeholder = input('Chọn ngày');
  readonly range = input(false);
  readonly format = input('dd/MM/yyyy');
  readonly size = input<'large' | 'small' | 'default'>('default');
  readonly allowClear = input(true);
  readonly mode = input<PickerMode>('date');

  readonly valueChange = output<Date | Date[] | null>();

  readonly rangePlaceholder: [string, string] = ['Từ ngày', 'Đến ngày'];

  onModelChange(val: Date | Date[] | null): void {
    this.emitValue(val);
    this.valueChange.emit(val);
    this.markTouched();
  }
}
