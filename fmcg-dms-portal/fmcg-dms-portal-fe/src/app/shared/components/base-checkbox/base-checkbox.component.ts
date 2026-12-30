import {
  Component,
  ChangeDetectionStrategy,
  forwardRef,
  input,
  output,
} from '@angular/core';
import { NG_VALUE_ACCESSOR, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { BaseControlValueAccessor } from '../../utils/control-value-accessor.base';

@Component({
  selector: 'app-base-checkbox',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, FormsModule, NzCheckboxModule],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => BaseCheckboxComponent),
      multi: true,
    },
  ],
  template: `
    <label
      nz-checkbox
      [nzIndeterminate]="indeterminate()"
      [nzDisabled]="disabled"
      [ngModel]="!!value"
      (ngModelChange)="onModelChange($event)"
    >
      <ng-content />
      @if (label()) {
        {{ label() }}
      }
    </label>
  `,
})
export class BaseCheckboxComponent extends BaseControlValueAccessor<boolean> {
  readonly label = input('');
  readonly indeterminate = input(false);
  readonly checkedChange = output<boolean>();

  onModelChange(val: boolean): void {
    this.emitValue(val);
    this.checkedChange.emit(val);
    this.markTouched();
  }
}
