export interface Order {
  id: string;
  orderNumber: string;
  channel: string;
  customerName: string;
  shippingAddress?: string | null;
  status: string;
  subtotal: number;
  discount: number;
  tax: number;
  shippingFee: number;
  total: number;
  currency: string;
  warehouseId?: string | null;
}

export interface CreateOrderLineRequest {
  sku: string;
  productName: string;
  quantity: number;
  unitPrice: number;
}

export interface CreateOrderRequest {
  orderNumber: string;
  customerName: string;
  channel?: string | null;
  externalOrderId?: string | null;
  idempotencyKey?: string | null;
  shippingAddress?: string | null;
  lines: CreateOrderLineRequest[];
}
