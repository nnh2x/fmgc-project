export interface Shipment {
  id: string;
  orderId: string;
  shipmentNumber: string;
  carrier: string;
  trackingNumber?: string | null;
  status: string;
}

export interface CreateShipmentRequest {
  orderId: string;
  shipmentNumber: string;
  carrier: string;
  fulfillmentId?: string | null;
  trackingNumber?: string | null;
}
