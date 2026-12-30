export interface Tenant {
  id: string;
  name: string;
  slug: string;
  status: string;
  createdAtUtc: string;
}

export interface CreateTenantRequest {
  name: string;
  slug: string;
}

export interface TenantMember {
  membershipId: string;
  userId: string;
  email: string;
  displayName?: string | null;
  status: string;
  isDefault: boolean;
  roles: string[];
  joinedAtUtc?: string | null;
}
