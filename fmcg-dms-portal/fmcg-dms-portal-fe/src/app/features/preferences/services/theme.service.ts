import { Injectable } from '@angular/core';
import {
  FONT_FAMILY_MAP,
  FONT_SIZE_MAP,
  FONT_WEIGHT_MAP,
  PreferencesState,
} from '../models/preferences.model';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  apply(state: PreferencesState): void {
    const root = document.documentElement;
    const body = document.body;
    const isDark = this.resolveDark(state.theme);

    root.classList.toggle('dark', isDark);
    root.setAttribute('data-theme', isDark ? 'dark' : 'light');
    root.setAttribute('data-font-size', state.fontSize || 'md');
    root.setAttribute('data-font-family', state.fontFamily || 'system');
    root.setAttribute('data-font-weight', state.fontWeight || 'normal');

    // Primary color (design tokens + ant)
    const primary = state.themeColorPrimary;
    const primaryHover = this.adjustColor(primary, -15);
    const primaryActive = this.adjustColor(primary, -30);

    root.style.setProperty('--color-primary', primary);
    root.style.setProperty('--color-primary-hover', primaryHover);
    root.style.setProperty('--color-primary-active', primaryActive);
    root.style.setProperty('--primary-color', primary);
    root.style.setProperty('--sui-color-primary', primary);
    root.style.setProperty('--ant-primary-color', primary);
    root.style.setProperty('--ant-color-primary', primary);
    root.style.setProperty('--ant-color-primary-hover', primaryHover);
    root.style.setProperty('--ant-color-primary-active', primaryActive);
    root.style.setProperty('--ant-border-radius', `${state.themeRadius}px`);
    root.style.setProperty('--sui-radius-md', `${state.themeRadius}px`);
    root.style.setProperty('--radius-md', `${state.themeRadius}px`);

    // Typography — drive everything via CSS variables
    const family = FONT_FAMILY_MAP[state.fontFamily] ?? FONT_FAMILY_MAP.system;
    const size = FONT_SIZE_MAP[state.fontSize] ?? FONT_SIZE_MAP.md;
    const weight = FONT_WEIGHT_MAP[state.fontWeight] ?? FONT_WEIGHT_MAP.normal;

    root.style.setProperty('--app-font-family', family);
    root.style.setProperty('--app-font-size', size.base);
    root.style.setProperty('--app-font-scale', size.scale);
    root.style.setProperty('--app-font-weight', weight);
    root.style.setProperty('--sui-font-family', family);
    root.style.setProperty('--sui-font-size-md', size.base);

    // Ant Design token overrides (css-in-js static css file still needs cascade)
    root.style.setProperty('--ant-font-size', size.base);
    root.style.setProperty('--ant-font-size-lg', `calc(${size.base} + 2px)`);
    root.style.setProperty('--ant-font-size-sm', `calc(${size.base} - 2px)`);
    root.style.setProperty('--ant-font-family', family);

    // Force on html + body (highest cascade for base text)
    root.style.fontSize = size.base;
    root.style.fontFamily = family;
    root.style.fontWeight = weight;

    body.style.fontSize = size.base;
    body.style.fontFamily = family;
    body.style.fontWeight = weight;

    // Filters
    const filters: string[] = [];
    if (state.colorGrayMode) filters.push('grayscale(1)');
    if (state.colorBlindMode) filters.push('contrast(1.2) saturate(1.4)');
    body.style.filter = filters.length ? filters.join(' ') : '';

    body.style.backgroundColor = isDark ? '#0b0f17' : '#f6f8fb';
    body.style.color = isDark ? 'rgba(255,255,255,0.9)' : '#172033';
  }

  resolveDark(theme: PreferencesState['theme']): boolean {
    if (theme === 'dark') return true;
    if (theme === 'light') return false;
    return window.matchMedia('(prefers-color-scheme: dark)').matches;
  }

  private adjustColor(hex: string, amount: number): string {
    const num = parseInt(hex.replace('#', ''), 16);
    const r = Math.min(255, Math.max(0, (num >> 16) + amount));
    const g = Math.min(255, Math.max(0, ((num >> 8) & 0x00ff) + amount));
    const b = Math.min(255, Math.max(0, (num & 0x0000ff) + amount));
    return `#${((r << 16) | (g << 8) | b).toString(16).padStart(6, '0')}`;
  }
}
