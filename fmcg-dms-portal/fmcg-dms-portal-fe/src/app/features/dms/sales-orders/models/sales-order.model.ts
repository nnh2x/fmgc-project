export interface SalesOrder {
  id: string;
  orderNumber?: any;
  distributorId?: any;
  outletId?: any;
  status?: any;
  totalAmount?: any;
}

export type CreateSalesOrderRequest = Record<string, unknown>;
