import {
  Component,
  ChangeDetectionStrategy,
  inject,
  signal,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators,
  AbstractControl,
  ValidationErrors,
} from '@angular/forms';
import { RouterLink } from '@angular/router';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';

import { AuthStore } from '../../store/auth.store';
import { AuthService } from '../../services/auth.service';
import { environment } from '../../../../../environments/environment';

export type FormMode = 'login' | 'register' | 'forgotPassword' | 'codeLogin';

@Component({
  selector: 'app-login',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    NzFormModule,
    NzInputModule,
    NzButtonModule,
    NzCheckboxModule,
    NzIconModule,
  ],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  readonly authStore = inject(AuthStore);
  private readonly authService = inject(AuthService);
  private readonly message = inject(NzMessageService);

  readonly formMode = signal<FormMode>('login');
  readonly isDark = signal(false);
  readonly captchaCountdown = signal(0);
  readonly forgotCountdown = signal(0);
  readonly appTitle = environment.appTitle;
  readonly formKey = this.formMode.asReadonly();

  private captchaTimer: ReturnType<typeof setInterval> | null = null;
  private forgotTimer: ReturnType<typeof setInterval> | null = null;

  readonly mfaForm = this.fb.nonNullable.group({
    code: ['', [Validators.required, Validators.minLength(4), Validators.maxLength(8)]],
  });

  readonly passwordForm = this.fb.nonNullable.group({
    username: ['admin@authentication.local', [Validators.required, Validators.email]],
    password: ['ChangeMe!12345', [Validators.required, Validators.minLength(8)]],
  });

  readonly codeForm = this.fb.nonNullable.group({
    phoneNumber: ['', [Validators.required, Validators.pattern(/^0\d{9,10}$/)]],
    captcha: ['', [Validators.required]],
  });

  readonly forgotForm = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
  });

  readonly registerForm = this.fb.nonNullable.group(
    {
      username: ['', [Validators.required, Validators.minLength(4)]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      confirm: ['', [Validators.required]],
      termsAgreement: [false, [Validators.requiredTrue]],
    },
    { validators: [this.passwordMatchValidator] }
  );

  setFormMode(mode: FormMode): void {
    this.formMode.set(mode);
  }

  toggleTheme(): void {
    this.isDark.update((v) => !v);
    document.documentElement.classList.toggle('dark', this.isDark());
  }

  onMfaVerify(): void {
    if (this.mfaForm.invalid) {
      this.markDirty(this.mfaForm);
      return;
    }
    this.authStore.verifyMfa({ code: this.mfaForm.getRawValue().code.trim() });
  }

  onPasswordLogin(): void {
    if (this.passwordForm.invalid) {
      this.markDirty(this.passwordForm);
      return;
    }
    const { username, password } = this.passwordForm.getRawValue();
    this.authStore.login({ username, password, loginType: 'password' });
  }

  onCodeLogin(): void {
    if (this.codeForm.invalid) {
      this.markDirty(this.codeForm);
      return;
    }
    this.message.success('Đăng nhập thành công');
  }

  onSendCaptcha(): void {
    const phone = this.codeForm.controls.phoneNumber;
    if (phone.invalid) {
      phone.markAsDirty();
      phone.updateValueAndValidity();
      this.message.warning('Vui lòng nhập số điện thoại hợp lệ');
      return;
    }
    if (this.captchaCountdown() > 0) return;
    this.message.success('Gửi mã thành công');
    this.startCaptchaCountdown(60);
  }

  onForgotPassword(): void {
    if (this.forgotForm.invalid) {
      this.markDirty(this.forgotForm);
      return;
    }
    if (this.forgotCountdown() > 0) return;
    const { email } = this.forgotForm.getRawValue();
    this.authService.forgotPassword(email).subscribe({
      next: () => {
        this.message.success('Nếu email tồn tại, hệ thống đã gửi hướng dẫn đặt lại mật khẩu');
        this.startForgotCountdown(30);
      },
      error: () => {
        // error interceptor already toasts
      },
    });
  }

  onRegister(): void {
    if (this.registerForm.invalid) {
      this.markDirty(this.registerForm);
      return;
    }
    this.message.success('Đăng ký thành công');
    this.setFormMode('login');
  }

  private passwordMatchValidator(group: AbstractControl): ValidationErrors | null {
    const password = group.get('password')?.value;
    const confirm = group.get('confirm')?.value;
    if (!confirm) return null;
    return password === confirm ? null : { passwordMismatch: true };
  }

  private markDirty(form: { controls: Record<string, AbstractControl> }): void {
    Object.values(form.controls).forEach((control) => {
      control.markAsDirty();
      control.updateValueAndValidity({ onlySelf: true });
    });
  }

  private startCaptchaCountdown(seconds: number): void {
    this.captchaCountdown.set(seconds);
    if (this.captchaTimer) clearInterval(this.captchaTimer);
    this.captchaTimer = setInterval(() => {
      const next = this.captchaCountdown() - 1;
      this.captchaCountdown.set(next);
      if (next <= 0 && this.captchaTimer) {
        clearInterval(this.captchaTimer);
        this.captchaTimer = null;
      }
    }, 1000);
  }

  private startForgotCountdown(seconds: number): void {
    this.forgotCountdown.set(seconds);
    if (this.forgotTimer) clearInterval(this.forgotTimer);
    this.forgotTimer = setInterval(() => {
      const next = this.forgotCountdown() - 1;
      this.forgotCountdown.set(next);
      if (next <= 0 && this.forgotTimer) {
        clearInterval(this.forgotTimer);
        this.forgotTimer = null;
      }
    }, 1000);
  }
}
