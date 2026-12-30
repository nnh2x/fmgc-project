import { ApplicationConfig, provideZoneChangeDetection, importProvidersFrom } from '@angular/core';
import { provideRouter, withHashLocation } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideAnimations } from '@angular/platform-browser/animations';
import { provideNzI18n, vi_VN } from 'ng-zorro-antd/i18n';
import { provideNzIcons } from 'ng-zorro-antd/icon';
import { FormsModule } from '@angular/forms';
import {
  LeftOutline,
  MoonOutline,
  SunOutline,
  LayoutOutline,
  UserOutline,
  LockOutline,
  SettingOutline,
  LogoutOutline,
  MenuFoldOutline,
  MenuUnfoldOutline,
  DashboardOutline,
  TeamOutline,
  SearchOutline,
  BellOutline,
  MessageOutline,
  DollarOutline,
  ShoppingCartOutline,
  NotificationOutline,
  DesktopOutline,
  ReloadOutline,
  CopyOutline,
  QuestionCircleOutline,
  CloseOutline,
  ArrowUpOutline,
  ArrowDownOutline,
  EnterOutline,
  PlusOutline,
  FolderOutline,
  AppstoreOutline,
  HomeOutline,
  UpOutline,
  DownOutline,
  HolderOutline,
  EditOutline,
  DeleteOutline,
  EyeOutline,
  VerticalAlignTopOutline,
  FilterOutline,
  CloseCircleOutline,
  CheckOutline,
  StopOutline,
  SafetyCertificateOutline,
  FileSearchOutline,
} from '@ant-design/icons-angular/icons';

import { routes } from './app.routes';
import { environment } from '../environments/environment';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { apiNotifyInterceptor } from './core/interceptors/api-notify.interceptor';
import { apiBaseInterceptor } from './core/interceptors/api-base.interceptor';

const icons = [
  LeftOutline,
  MoonOutline,
  SunOutline,
  LayoutOutline,
  UserOutline,
  LockOutline,
  SettingOutline,
  LogoutOutline,
  MenuFoldOutline,
  MenuUnfoldOutline,
  DashboardOutline,
  TeamOutline,
  SearchOutline,
  BellOutline,
  MessageOutline,
  DollarOutline,
  ShoppingCartOutline,
  NotificationOutline,
  DesktopOutline,
  ReloadOutline,
  CopyOutline,
  QuestionCircleOutline,
  CloseOutline,
  ArrowUpOutline,
  ArrowDownOutline,
  EnterOutline,
  PlusOutline,
  FolderOutline,
  AppstoreOutline,
  HomeOutline,
  UpOutline,
  DownOutline,
  HolderOutline,
  EditOutline,
  DeleteOutline,
  EyeOutline,
  VerticalAlignTopOutline,
  FilterOutline,
  CloseCircleOutline,
  CheckOutline,
  StopOutline,
  SafetyCertificateOutline,
  FileSearchOutline,
];

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(
      routes,
      ...(environment.useHash ? [withHashLocation()] : [])
    ),
    provideHttpClient(
      withInterceptors([apiBaseInterceptor, authInterceptor, apiNotifyInterceptor])
    ),
    provideAnimations(),
    provideNzI18n(vi_VN),
    provideNzIcons(icons),
    importProvidersFrom(FormsModule),
  ],
};
