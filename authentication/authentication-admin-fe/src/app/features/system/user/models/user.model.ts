export interface UserRoleSummary {
  id: string;
  name: string;
  isSystem: boolean;
}

export interface AdminUser {
  id: string;
  email: string;
  status: string;
  emailConfirmed: boolean;
  firstName?: string | null;
  lastName?: string | null;
  displayName?: string | null;
  phoneNumber?: string | null;
  accountType?: string | null;
  mustChangePassword?: boolean;
  lastLoginAtUtc?: string | null;
  createdAtUtc: string;
  membershipCount: number;
  membershipId?: string | null;
  roles: UserRoleSummary[];
}

export interface UserAccess {
  userId: string;
  email: string;
  membershipId?: string | null;
  tenantId?: string | null;
  roles: UserRoleSummary[];
  permissions: string[];
}

export interface CreateAdminUserRequest {
  email: string;
  password?: string;
  firstName?: string;
  lastName?: string;
  phoneNumber?: string;
  accountType?: string;
  tenantId?: string | null;
  roleId?: string | null;
  roleIds?: string[];
  sendInvitation?: boolean;
  forcePasswordChange?: boolean;
}

export interface UpdateAdminUserRequest {
  firstName?: string | null;
  lastName?: string | null;
  displayName?: string | null;
  phoneNumber?: string | null;
  status?: string | null;
  newPassword?: string | null;
  accountType?: string | null;
  forcePasswordChange?: boolean | null;
}

export interface SetUserRolesRequest {
  tenantId: string;
  roleIds: string[];
}

export interface UserApiDto {
  id: string;
  email: string;
  status: string;
  emailConfirmed: boolean;
  firstName?: string | null;
  lastName?: string | null;
  displayName?: string | null;
  phoneNumber?: string | null;
  accountType?: string | null;
  mustChangePassword?: boolean;
  lastLoginAtUtc?: string | null;
  createdAtUtc: string;
  membershipCount: number;
  membershipId?: string | null;
  roles?: Array<{ id: string; name: string; isSystem: boolean }>;
}

export interface UserAccessApiDto {
  userId: string;
  email: string;
  membershipId?: string | null;
  tenantId?: string | null;
  roles?: Array<{ id: string; name: string; isSystem: boolean }>;
  permissions?: string[];
}

function mapRole(r: { id: string; name: string; isSystem: boolean }): UserRoleSummary {
  return {
    id: r.id,
    name: r.name,
    isSystem: !!r.isSystem,
  };
}

export function mapUserDto(dto: UserApiDto): AdminUser {
  return {
    ...dto,
    membershipId: dto.membershipId ?? null,
    roles: (dto.roles ?? []).map(mapRole),
  };
}

export function mapUserAccessDto(dto: UserAccessApiDto): UserAccess {
  return {
    userId: dto.userId,
    email: dto.email,
    membershipId: dto.membershipId ?? null,
    tenantId: dto.tenantId ?? null,
    roles: (dto.roles ?? []).map(mapRole),
    permissions: dto.permissions ?? [],
  };
}
