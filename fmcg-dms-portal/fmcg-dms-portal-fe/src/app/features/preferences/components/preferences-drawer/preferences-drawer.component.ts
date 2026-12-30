import {
  Component,
  ChangeDetectionStrategy,
  inject,
  input,
  output,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzDrawerModule } from 'ng-zorro-antd/drawer';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzSliderModule } from 'ng-zorro-antd/slider';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import { NzBadgeModule } from 'ng-zorro-antd/badge';
import { NzRadioModule } from 'ng-zorro-antd/radio';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzColorPickerModule } from 'ng-zorro-antd/color-picker';
import { NzSelectModule } from 'ng-zorro-antd/select';

import {
  BUILTIN_THEME_COLORS,
  BuiltinThemeType,
  FontFamilyType,
  FontSizeType,
  FontWeightType,
  NavigationType,
  PreferencesState,
  ThemeType,
} from '../../models/preferences.model';
import { PreferencesStore } from '../../store/preferences.store';
import { AuthStore } from '../../../auth/store/auth.store';

interface ThemePreset {
  type: ThemeType;
  name: string;
  icon: string;
}

interface NavPreset {
  type: NavigationType;
  name: string;
  tip: string;
}

interface ColorPreset {
  value: BuiltinThemeType;
  label: string;
  color: string;
}

interface SelectOption<T extends string> {
  value: T;
  label: string;
  preview?: string;
}

@Component({
  selector: 'app-preferences-drawer',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    NzDrawerModule,
    NzDividerModule,
    NzButtonModule,
    NzIconModule,
    NzSwitchModule,
    NzSliderModule,
    NzInputNumberModule,
    NzTooltipModule,
    NzBadgeModule,
    NzRadioModule,
    NzColorPickerModule,
    NzSelectModule,
  ],
  templateUrl: './preferences-drawer.component.html',
  styleUrl: './preferences-drawer.component.scss',
})
export class PreferencesDrawerComponent {
  readonly prefsStore = inject(PreferencesStore);
  private readonly authStore = inject(AuthStore);
  private readonly message = inject(NzMessageService);

  readonly open = input(false);
  readonly openChange = output<boolean>();

  readonly fontFamilyOptions: SelectOption<FontFamilyType>[] = [
    { value: 'system', label: 'System UI', preview: 'Aa Hệ thống' },
    { value: 'inter', label: 'Inter', preview: 'Aa Inter' },
    { value: 'roboto', label: 'Roboto', preview: 'Aa Roboto' },
    { value: 'opensans', label: 'Open Sans', preview: 'Aa Open Sans' },
    { value: 'nunito', label: 'Nunito', preview: 'Aa Nunito' },
    { value: 'monospace', label: 'Monospace', preview: 'Aa Code' },
  ];

  readonly fontSizeOptions: SelectOption<FontSizeType>[] = [
    { value: 'sm', label: 'Nhỏ (12px)' },
    { value: 'md', label: 'Vừa (14px)' },
    { value: 'lg', label: 'Lớn (16px)' },
    { value: 'xl', label: 'Rất lớn (18px)' },
  ];

  readonly fontWeightOptions: SelectOption<FontWeightType>[] = [
    { value: 'normal', label: 'Thường (400)' },
    { value: 'medium', label: 'Medium (500)' },
    { value: 'semibold', label: 'Semi Bold (600)' },
  ];

  readonly themePresets: ThemePreset[] = [
    { type: 'light', name: 'Sáng', icon: 'sun' },
    { type: 'dark', name: 'Tối', icon: 'moon' },
    { type: 'auto', name: 'Hệ thống', icon: 'desktop' },
  ];

  readonly navPresets: NavPreset[] = [
    { type: 'side-navigation', name: 'Side', tip: 'Menu dọc bên trái' },
    { type: 'top-navigation', name: 'Top', tip: 'Menu ngang trên header' },
    { type: 'two-column-navigation', name: 'Two Column', tip: 'Hai cột menu' },
    { type: 'mixed-navigation', name: 'Mixed', tip: 'Kết hợp top + side' },
  ];

  readonly colorPresets: ColorPreset[] = (
    Object.entries(BUILTIN_THEME_COLORS) as [
      Exclude<BuiltinThemeType, 'custom'>,
      string,
    ][]
  ).map(([value, color]) => ({
    value,
    color,
    label: value.charAt(0).toUpperCase() + value.slice(1),
  }));

  close(): void {
    this.openChange.emit(false);
  }

  setPref<K extends keyof PreferencesState>(key: K, value: PreferencesState[K]): void {
    this.prefsStore.setPreference(key, value);
  }

  changeTheme(theme: ThemeType): void {
    this.prefsStore.changeSiteTheme(theme);
  }

  changeBuiltin(value: BuiltinThemeType, color: string): void {
    this.prefsStore.changeBuiltinTheme(value, color);
  }

  onCustomColor(color: string): void {
    const hex = color.startsWith('#') ? color : `#${color}`;
    this.prefsStore.changeBuiltinTheme('custom', hex);
  }

  changeNavigation(navigationStyle: NavigationType): void {
    this.prefsStore.changeNavigationStyle(navigationStyle);
  }

  reset(): void {
    this.prefsStore.reset();
    this.message.success('Đã khôi phục cài đặt mặc định');
  }

  async copyPreferences(): Promise<void> {
    try {
      const snapshot = {
        theme: this.prefsStore.theme(),
        themeColorPrimary: this.prefsStore.themeColorPrimary(),
        navigationStyle: this.prefsStore.navigationStyle(),
        sidebarEnable: this.prefsStore.sidebarEnable(),
        sidebarCollapsed: this.prefsStore.sidebarCollapsed(),
        sidebarWidth: this.prefsStore.sidebarWidth(),
        sidebarTheme: this.prefsStore.sidebarTheme(),
        tabbarEnable: this.prefsStore.tabbarEnable(),
        enableFooter: this.prefsStore.enableFooter(),
        themeRadius: this.prefsStore.themeRadius(),
      };
      await navigator.clipboard.writeText(JSON.stringify(snapshot, null, 2));
      this.message.success('Đã copy preferences vào clipboard');
    } catch {
      this.message.error('Không thể copy');
    }
  }

  clearAndLogout(): void {
    this.prefsStore.clearStorage();
    this.prefsStore.reset();
    this.authStore.logout();
    this.close();
  }
}
