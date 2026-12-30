export interface OmsReturn {
  id: string;
  returnNumber: any;
  orderId: any;
  sku: any;
  quantity: any;
  reason: any;
  status: any;
  refundAmount: any;
}

export interface CreateOmsReturnRequest {
  orderId?: any;
  returnNumber?: any;
  reason?: any;
  sku?: any;
  quantity?: any;
}
