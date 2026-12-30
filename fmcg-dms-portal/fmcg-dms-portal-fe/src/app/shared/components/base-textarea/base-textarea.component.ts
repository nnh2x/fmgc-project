import {
  Component,
  ChangeDetectionStrategy,
  forwardRef,
  input,
  output,
} from '@angular/core';
import { NG_VALUE_ACCESSOR, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { NzInputModule } from 'ng-zorro-antd/input';
import { BaseControlValueAccessor } from '../../utils/control-value-accessor.base';

@Component({
  selector: 'app-base-textarea',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, FormsModule, NzInputModule],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => BaseTextareaComponent),
      multi: true,
    },
  ],
  template: `
    <textarea
      nz-input
      [rows]="rows()"
      [placeholder]="placeholder()"
      [disabled]="disabled"
      [readOnly]="readonly()"
      [attr.maxlength]="maxLength()"
      [ngModel]="value"
      (ngModelChange)="onModelChange($event)"
      (blur)="onBlur()"
      [style.resize]="autoSize() ? 'none' : null"
    ></textarea>
    @if (showCount() && maxLength()) {
      <div class="sui-count">{{ (value?.length || 0) }} / {{ maxLength() }}</div>
    }
  `,
  styles: `
    :host { display: block; width: 100%; }
    textarea { width: 100%; border-radius: var(--sui-radius-md, 6px); }
    .sui-count {
      margin-top: 4px;
      text-align: right;
      font-size: 12px;
      color: var(--sui-color-text-tertiary);
    }
  `,
})
export class BaseTextareaComponent extends BaseControlValueAccessor<string> {
  readonly placeholder = input('');
  readonly rows = input(4);
  readonly maxLength = input<number | null>(null);
  readonly showCount = input(false);
  readonly readonly = input(false);
  readonly autoSize = input(false);

  readonly valueChange = output<string | null>();

  onModelChange(val: string): void {
    this.emitValue(val);
    this.valueChange.emit(val);
  }

  onBlur(): void {
    this.markTouched();
  }
}
