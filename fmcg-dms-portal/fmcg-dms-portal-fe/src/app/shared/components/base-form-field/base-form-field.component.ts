import { Component, ChangeDetectionStrategy, input, contentChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NgControl } from '@angular/forms';

@Component({
  selector: 'app-base-form-field',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule],
  template: `
    <div class="sui-field" [class.is-invalid]="showError">
      @if (label()) {
        <label class="sui-field__label">
          {{ label() }}
          @if (required()) {
            <span class="sui-field__required">*</span>
          }
        </label>
      }
      <div class="sui-field__control">
        <ng-content />
      </div>
      @if (hint() && !showError) {
        <div class="sui-field__hint">{{ hint() }}</div>
      }
      @if (showError) {
        <div class="sui-field__error">{{ errorMessage() || defaultError }}</div>
      }
    </div>
  `,
  styleUrl: './base-form-field.component.scss',
})
export class BaseFormFieldComponent {
  readonly label = input('');
  readonly required = input(false);
  readonly hint = input('');
  readonly errorMessage = input('');

  /** Optional projected control with NgControl — parent can set [error]="true" instead */
  readonly forceError = input(false);

  get showError(): boolean {
    return this.forceError();
  }

  get defaultError(): string {
    return 'Trường này không hợp lệ';
  }
}
