import {
  Component,
  ChangeDetectionStrategy,
  forwardRef,
  input,
  output,
} from '@angular/core';
import { NG_VALUE_ACCESSOR, NG_VALIDATORS, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { BaseControlValueAccessor } from '../../utils/control-value-accessor.base';

type InputType = 'text' | 'password' | 'email' | 'number' | 'search' | 'tel' | 'url';

@Component({
  selector: 'app-base-input',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, FormsModule, NzInputModule, NzIconModule],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => BaseInputComponent),
      multi: true,
    },
    {
      provide: NG_VALIDATORS,
      useExisting: forwardRef(() => BaseInputComponent),
      multi: true,
    },
  ],
  templateUrl: './base-input.component.html',
  styleUrl: './base-input.component.scss',
})
export class BaseInputComponent extends BaseControlValueAccessor<string | number> {
  readonly type = input<InputType>('text');
  readonly placeholder = input('');
  readonly size = input<'large' | 'small' | 'default'>('default');
  readonly clearable = input(true);
  readonly readonly = input(false);
  readonly maxLength = input<number | null>(null);
  readonly showCount = input(false);
  readonly prefixIcon = input<string | null>(null);
  readonly suffixIcon = input<string | null>(null);
  readonly status = input<'error' | 'warning' | ''>('');

  readonly valueChange = output<string | number | null>();
  readonly blurred = output<void>();
  readonly enter = output<void>();

  onModelChange(val: string | number): void {
    this.emitValue(val);
    this.valueChange.emit(val);
  }

  onBlur(): void {
    this.markTouched();
    this.blurred.emit();
  }

  onEnter(): void {
    this.enter.emit();
  }

  get resolvedStatus(): 'error' | 'warning' | '' {
    if (this.status()) return this.status();
    return this.invalid ? 'error' : '';
  }
}
