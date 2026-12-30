import { ChangeDetectorRef, Directive, Injector, inject } from '@angular/core';
import {
  AbstractControl,
  ControlValueAccessor,
  NgControl,
  ValidationErrors,
  Validator,
} from '@angular/forms';

/**
 * Base helper for shared form controls implementing ControlValueAccessor.
 */
@Directive()
export abstract class BaseControlValueAccessor<T = unknown>
  implements ControlValueAccessor, Validator
{
  protected readonly cdr = inject(ChangeDetectorRef);
  private readonly injector = inject(Injector);

  disabled = false;
  value: T | null = null;

  private onChange: (value: T | null) => void = () => undefined;
  private onTouched: () => void = () => undefined;

  writeValue(value: T | null): void {
    this.value = value;
    this.cdr.markForCheck();
  }

  registerOnChange(fn: (value: T | null) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
    this.cdr.markForCheck();
  }

  validate(_control: AbstractControl): ValidationErrors | null {
    return null;
  }

  protected emitValue(value: T | null): void {
    this.value = value;
    this.onChange(value);
    this.cdr.markForCheck();
  }

  protected markTouched(): void {
    this.onTouched();
  }

  /** Resolve NgControl lazily to avoid cyclic DI */
  get ngControl(): NgControl | null {
    try {
      return this.injector.get(NgControl, null, { optional: true, self: true });
    } catch {
      return null;
    }
  }

  get control(): AbstractControl | null {
    return this.ngControl?.control ?? null;
  }

  get invalid(): boolean {
    const c = this.control;
    return !!(c && c.invalid && (c.dirty || c.touched));
  }
}
