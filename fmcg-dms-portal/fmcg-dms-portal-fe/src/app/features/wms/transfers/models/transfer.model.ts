export interface Transfer {
  id: string;
  documentNo: any;
  fromWarehouseId: any;
  toWarehouseId: any;
  sku: any;
  quantity: any;
  status: any;
}

export interface CreateTransferRequest {
  fromWarehouseId?: any;
  toWarehouseId?: any;
  documentNo?: any;
  sku?: any;
  quantity?: any;
}
