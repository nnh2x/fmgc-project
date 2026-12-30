export interface Visit {
  id: string;
  outletId?: any;
  distributorId?: any;
  salesRepUserId?: any;
  status?: any;
  plannedAtUtc?: any;
}

export type CreateVisitRequest = Record<string, unknown>;
