export interface Route {
  id: string;
  code?: string;
  name?: string;
  distributorId?: string;
  regionCode?: string;
  assignedSalesRepUserId?: string | null;
  outletIds?: string[];
  status?: any;
}

export interface CreateRouteRequest {
  distributorId: string;
  code: string;
  name: string;
  regionCode?: string | null;
  assignedSalesRepUserId?: string | null;
  outletIds?: string[] | null;
}
