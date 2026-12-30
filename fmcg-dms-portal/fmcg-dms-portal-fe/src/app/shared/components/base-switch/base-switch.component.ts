import {
  Component,
  ChangeDetectionStrategy,
  forwardRef,
  input,
  output,
} from '@angular/core';
import { NG_VALUE_ACCESSOR, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { BaseControlValueAccessor } from '../../utils/control-value-accessor.base';

@Component({
  selector: 'app-base-switch',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, FormsModule, NzSwitchModule],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => BaseSwitchComponent),
      multi: true,
    },
  ],
  template: `
    <nz-switch
      [ngModel]="!!value"
      (ngModelChange)="onModelChange($event)"
      [nzDisabled]="disabled"
      [nzLoading]="loading()"
      [nzCheckedChildren]="checkedText()"
      [nzUnCheckedChildren]="unCheckedText()"
      [nzSize]="size()"
    />
  `,
})
export class BaseSwitchComponent extends BaseControlValueAccessor<boolean> {
  readonly loading = input(false);
  readonly checkedText = input('');
  readonly unCheckedText = input('');
  readonly size = input<'default' | 'small'>('default');
  readonly checkedChange = output<boolean>();

  onModelChange(val: boolean): void {
    this.emitValue(val);
    this.checkedChange.emit(val);
    this.markTouched();
  }
}
