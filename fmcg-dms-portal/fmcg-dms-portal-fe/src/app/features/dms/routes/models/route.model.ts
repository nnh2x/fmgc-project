export interface Route {
  id: string;
  code?: any;
  name?: any;
  distributorId?: any;
  regionCode?: any;
}

export type CreateRouteRequest = Record<string, unknown>;
