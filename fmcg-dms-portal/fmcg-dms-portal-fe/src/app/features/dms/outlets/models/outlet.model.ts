export interface Outlet {
  id: string;
  code?: any;
  name?: any;
  distributorId?: any;
  regionCode?: any;
  phone?: any;
}

export type CreateOutletRequest = Record<string, unknown>;
