export interface AppMenuItem {
  key: string;
  label: string;
  icon?: string;
  children?: AppMenuItem[];
}
