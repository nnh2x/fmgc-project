export type ThemeType = 'dark' | 'light' | 'auto';
export type NavigationType =
  | 'side-navigation'
  | 'top-navigation'
  | 'two-column-navigation'
  | 'mixed-navigation';
export type BuiltinThemeType =
  | 'red'
  | 'volcano'
  | 'orange'
  | 'gold'
  | 'yellow'
  | 'lime'
  | 'green'
  | 'cyan'
  | 'blue'
  | 'geekblue'
  | 'purple'
  | 'magenta'
  | 'gray'
  | 'custom';
export type TabsStyleType = 'brisk' | 'card' | 'chrome' | 'plain';
export type PageLayoutType = 'layout-left' | 'layout-center' | 'layout-right';

/** System font stacks */
export type FontFamilyType =
  | 'system'
  | 'inter'
  | 'roboto'
  | 'opensans'
  | 'nunito'
  | 'monospace';

export type FontSizeType = 'sm' | 'md' | 'lg' | 'xl';
export type FontWeightType = 'normal' | 'medium' | 'semibold';

export const FONT_FAMILY_MAP: Record<FontFamilyType, string> = {
  system:
    "-apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif",
  inter: "'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif",
  roboto: "'Roboto', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif",
  opensans: "'Open Sans', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif",
  nunito: "'Nunito', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif",
  monospace: "ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, 'Liberation Mono', monospace",
};

export const FONT_SIZE_MAP: Record<FontSizeType, { base: string; scale: string }> = {
  sm: { base: '12px', scale: '0.857' },
  md: { base: '14px', scale: '1' },
  lg: { base: '16px', scale: '1.143' },
  xl: { base: '18px', scale: '1.286' },
};

export const FONT_WEIGHT_MAP: Record<FontWeightType, string> = {
  normal: '400',
  medium: '500',
  semibold: '600',
};

export interface PreferencesState {
  // General
  watermark: boolean;
  watermarkContent: string;
  enableBackTopButton: boolean;
  pageLayout: PageLayoutType;
  language: string;
  enableDynamicTitle: boolean;

  // Theme
  theme: ThemeType;
  colorBlindMode: boolean;
  colorGrayMode: boolean;
  themeRadius: number;
  builtinTheme: BuiltinThemeType;
  themeColorPrimary: string;

  // Typography
  fontFamily: FontFamilyType;
  fontSize: FontSizeType;
  fontWeight: FontWeightType;

  // Animation
  transitionProgress: boolean;
  transitionLoading: boolean;
  transitionEnable: boolean;
  transitionName: string;

  // Layout
  navigationStyle: NavigationType;

  // Tabbar
  tabbarEnable: boolean;
  tabbarShowIcon: boolean;
  tabbarPersist: boolean;
  tabbarStyleType: TabsStyleType;
  tabbarShowMore: boolean;
  tabbarShowMaximize: boolean;

  // Sidebar
  sidebarEnable: boolean;
  sidebarWidth: number;
  sideCollapsedWidth: number;
  sidebarCollapsed: boolean;
  sidebarCollapseShowTitle: boolean;
  sidebarTheme: 'light' | 'dark';
  accordion: boolean;

  // Footer
  enableFooter: boolean;
  fixedFooter: boolean;
  companyName: string;
  companyWebsite: string;
  copyrightDate: string;
}

export const BUILTIN_THEME_COLORS: Record<Exclude<BuiltinThemeType, 'custom'>, string> = {
  red: '#f5222d',
  volcano: '#fa541c',
  orange: '#fa8c16',
  gold: '#faad14',
  yellow: '#fadb14',
  lime: '#a0d911',
  green: '#52c41a',
  cyan: '#13c2c2',
  blue: '#2563EB',
  geekblue: '#2f54eb',
  purple: '#722ed1',
  magenta: '#eb2f96',
  gray: '#bfbfbf',
};

export const DEFAULT_PREFERENCES: PreferencesState = {
  watermark: false,
  watermarkContent: 'react-antd-admin',
  enableBackTopButton: true,
  pageLayout: 'layout-right',
  language: 'vi-VN',
  enableDynamicTitle: true,

  theme: 'auto',
  colorBlindMode: false,
  colorGrayMode: false,
  themeRadius: 6,
  builtinTheme: 'blue',
  themeColorPrimary: '#2563EB',

  fontFamily: 'inter',
  fontSize: 'md',
  fontWeight: 'normal',

  transitionProgress: true,
  transitionLoading: true,
  transitionEnable: true,
  transitionName: 'fade-slide',

  navigationStyle: 'side-navigation',

  tabbarEnable: true,
  tabbarShowIcon: true,
  tabbarPersist: true,
  tabbarStyleType: 'chrome',
  tabbarShowMore: true,
  tabbarShowMaximize: true,

  sidebarEnable: true,
  sidebarWidth: 210,
  sideCollapsedWidth: 56,
  sidebarCollapsed: false,
  sidebarCollapseShowTitle: true,
  sidebarTheme: 'light',
  accordion: true,

  enableFooter: false,
  fixedFooter: true,
  companyName: 'Condor Hero',
  companyWebsite: 'http://github.com/condorheroblog/',
  copyrightDate: '2023',
};

export const PREFERENCES_STORAGE_KEY = 'react-antd-admin-preferences';
