export interface UserScope {
  id: string;
  userId: any;
  scopeType: any;
  scopeKey: any;
  scopeEntityId: any;
  isActive: any;
}

export interface CreateUserScopeRequest {
  userId?: any;
  scopeType?: any;
  scopeKey?: any;
  scopeEntityId?: any;
}
