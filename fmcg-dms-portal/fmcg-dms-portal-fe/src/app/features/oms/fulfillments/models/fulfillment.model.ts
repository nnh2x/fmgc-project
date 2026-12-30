export interface Fulfillment {
  id: string;
  fulfillmentNumber: any;
  orderId: any;
  warehouseId: any;
  status: any;
}

export interface CreateFulfillmentRequest {
  orderId?: any;
  warehouseId?: any;
  fulfillmentNumber?: any;
}
