export interface Execution {
  id: string;
  title: any;
  assigneeUserId: any;
  status: any;
  complianceScore: any;
  campaignId: any;
}

export interface CreateExecutionRequest {
  title?: any;
  assigneeUserId?: any;
  campaignId?: any;
  outletId?: any;
  checklistJson?: any;
}
