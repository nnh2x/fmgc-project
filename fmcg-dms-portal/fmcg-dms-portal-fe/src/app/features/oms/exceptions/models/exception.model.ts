export interface OrderException {
  id: string;
  orderId: string;
  type: string;
  title: string;
  status: string;
  priority: number;
  assigneeUserId?: string | null;
}

export interface CreateOrderExceptionRequest {
  orderId: string;
  type: string;
  title: string;
  description?: string | null;
  priority?: number;
}
