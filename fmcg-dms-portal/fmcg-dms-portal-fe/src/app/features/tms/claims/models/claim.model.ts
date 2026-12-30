export interface Claim {
  id: string;
  claimNumber: any;
  costType: any;
  amount: any;
  status: any;
  campaignId: any;
}

export interface CreateClaimRequest {
  claimNumber?: any;
  costType?: any;
  amount?: any;
  campaignId?: any;
  notes?: any;
}
