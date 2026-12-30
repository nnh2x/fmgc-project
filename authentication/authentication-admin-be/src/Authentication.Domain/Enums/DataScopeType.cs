namespace Authentication.Domain.Enums;

/// <summary>Data access boundary evaluated together with permissions (ABAC/scope).</summary>
public enum DataScopeType
{
    Global = 0,
    Tenant = 1,
    Organization = 2,
    Department = 3,
    Region = 4,
    Area = 5,
    Distributor = 6,
    Warehouse = 7,
    Store = 8,
    Assigned = 9,
    Own = 10
}
