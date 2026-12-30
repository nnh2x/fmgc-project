export interface Role {
  id: string;
  name: string;
  code: string;
  description?: string;
  status: 'active' | 'inactive';
  scope?: string;
  tenantId?: string | null;
  isSystem?: boolean;
  isDefault?: boolean;
  isActive?: boolean;
  permissions?: string[];
  createdAt: string;
  updatedAt: string;
}

export interface RoleState {
  roles: Role[];
  selectedRole: Role | null;
  loading: boolean;
  submitting: boolean;
  error: string | null;
}

export interface RoleApiDto {
  id: string;
  name: string;
  description?: string | null;
  scope: string;
  tenantId?: string | null;
  isSystem: boolean;
  isDefault: boolean;
  isActive?: boolean;
  permissions: string[];
}

export interface PermissionApiDto {
  id: string;
  code: string;
  name: string;
  description?: string | null;
  module: string;
  resource: string;
  action: string;
  isSystem: boolean;
  isActive: boolean;
}

export interface Permission {
  id: string;
  code: string;
  name: string;
  description?: string;
  module: string;
  resource: string;
  action: string;
  isSystem: boolean;
  isActive: boolean;
}

export function mapRoleDto(dto: RoleApiDto): Role {
  return {
    id: dto.id,
    name: dto.name,
    code: dto.name.toUpperCase().replace(/\s+/g, '_'),
    description: dto.description ?? undefined,
    status: dto.isActive === false ? 'inactive' : 'active',
    scope: dto.scope,
    tenantId: dto.tenantId,
    isSystem: dto.isSystem,
    isDefault: dto.isDefault,
    isActive: dto.isActive !== false,
    permissions: dto.permissions ?? [],
    createdAt: new Date().toISOString(),
    updatedAt: new Date().toISOString(),
  };
}

export function mapPermissionDto(dto: PermissionApiDto): Permission {
  return {
    id: dto.id,
    code: dto.code,
    name: dto.name,
    description: dto.description ?? undefined,
    module: dto.module,
    resource: dto.resource,
    action: dto.action,
    isSystem: dto.isSystem,
    isActive: dto.isActive,
  };
}
