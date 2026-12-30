export interface CreditLimit {
  id: string;
  distributorId: any;
  limitAmount: any;
  outstandingAmount: any;
  available: any;
  currency: any;
}

export interface CreateCreditLimitRequest {
  distributorId?: any;
  limitAmount?: any;
  outstandingAmount?: any;
  currency?: any;
}
