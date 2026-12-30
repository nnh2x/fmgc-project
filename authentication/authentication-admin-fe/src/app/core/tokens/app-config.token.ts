import { InjectionToken } from '@angular/core';
import { environment } from '../../../environments/environment';

export interface AppConfig {
  production: boolean;
  apiBaseUrl: string;
  apiTimeout: number;
  baseHomePath: string;
  loginPath: string;
  appTitle: string;
  appNamespace: string;
  useHash: boolean;
  enableStoreDevtools: boolean;
  defaultLanguage: string;
}

export const APP_CONFIG = new InjectionToken<AppConfig>('APP_CONFIG', {
  providedIn: 'root',
  factory: () => ({ ...environment }),
});
