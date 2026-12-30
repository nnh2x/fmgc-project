import {
  Component,
  ChangeDetectionStrategy,
  forwardRef,
  input,
  output,
} from '@angular/core';
import { NG_VALUE_ACCESSOR, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { NzRadioModule } from 'ng-zorro-antd/radio';
import { BaseControlValueAccessor } from '../../utils/control-value-accessor.base';
import { BaseSelectOption } from '../base-select/base-select.types';

@Component({
  selector: 'app-base-radio',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, FormsModule, NzRadioModule],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => BaseRadioComponent),
      multi: true,
    },
  ],
  template: `
    <nz-radio-group
      [ngModel]="value"
      (ngModelChange)="onModelChange($event)"
      [nzDisabled]="disabled"
      [nzButtonStyle]="buttonStyle() ? 'solid' : 'outline'"
      [nzSize]="size()"
      [class.sui-radio-vertical]="vertical()"
    >
      @for (opt of options(); track $index) {
        @if (buttonStyle()) {
          <label nz-radio-button [nzValue]="opt.value" [nzDisabled]="!!opt.disabled">
            {{ opt.label }}
          </label>
        } @else {
          <label nz-radio [nzValue]="opt.value" [nzDisabled]="!!opt.disabled">
            {{ opt.label }}
          </label>
        }
      }
    </nz-radio-group>
  `,
  styles: `
    .sui-radio-vertical {
      display: flex;
      flex-direction: column;
      gap: 8px;
    }
  `,
})
export class BaseRadioComponent extends BaseControlValueAccessor<unknown> {
  readonly options = input<BaseSelectOption[]>([]);
  readonly vertical = input(false);
  readonly buttonStyle = input(false);
  readonly size = input<'large' | 'default' | 'small'>('default');
  readonly valueChange = output<unknown>();

  onModelChange(val: unknown): void {
    this.emitValue(val);
    this.valueChange.emit(val);
    this.markTouched();
  }
}
