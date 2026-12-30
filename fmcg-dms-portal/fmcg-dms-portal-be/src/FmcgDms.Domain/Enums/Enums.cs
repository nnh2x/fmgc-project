namespace FmcgDms.Domain.Enums;

public enum EntityStatus
{
    Draft = 0,
    Active = 1,
    Inactive = 2,
    Suspended = 3
}

public enum SalesOrderStatus
{
    Draft = 0,
    Submitted = 1,
    Approved = 2,
    Rejected = 3,
    Cancelled = 4,
    Fulfilled = 5
}

public enum VisitStatus
{
    Planned = 0,
    InProgress = 1,
    Completed = 2,
    Skipped = 3,
    Cancelled = 4
}

public enum DataScopeType
{
    Global = 0,
    Tenant = 1,
    Organization = 2,
    Region = 3,
    Area = 4,
    Distributor = 5,
    Warehouse = 6,
    Store = 7,
    Assigned = 8,
    Own = 9
}
