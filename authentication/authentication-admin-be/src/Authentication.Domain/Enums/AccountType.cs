namespace Authentication.Domain.Enums;

/// <summary>Account classification — does not replace Role or Permission.</summary>
public enum AccountType
{
    Internal = 0,
    Admin = 1,
    Distributor = 2,
    Retailer = 3,
    Store = 4,
    Sales = 5,
    Warehouse = 6,
    Customer = 7,
    Service = 8
}
