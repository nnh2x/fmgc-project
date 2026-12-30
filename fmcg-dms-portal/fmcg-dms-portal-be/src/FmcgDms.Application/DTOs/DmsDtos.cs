using FmcgDms.Domain.Enums;

namespace FmcgDms.Application.DTOs;

public sealed record DistributorDto(
    Guid Id, string Code, string Name, string? TaxCode, string? Phone, string? Email,
    string? Address, string? RegionCode, EntityStatus Status, DateTime CreatedAtUtc);

public sealed record CreateDistributorRequest(
    string Code, string Name, string? TaxCode, string? Phone, string? Email, string? Address, string? RegionCode);

public sealed record UpdateDistributorRequest(
    string Name, string? TaxCode, string? Phone, string? Email, string? Address, string? RegionCode);

public sealed record OutletDto(
    Guid Id, Guid DistributorId, string Code, string Name, string? Phone, string? Address,
    string? RegionCode, string? AreaCode, double? Latitude, double? Longitude, EntityStatus Status,
    string? DistributorName = null);

public sealed record CreateOutletRequest(
    Guid DistributorId, string Code, string Name, string? Phone, string? Address,
    string? RegionCode, string? AreaCode, double? Latitude, double? Longitude);

public sealed record UpdateOutletRequest(
    string Name, string? Phone, string? Address, string? RegionCode, string? AreaCode,
    double? Latitude, double? Longitude);

public sealed record SalesOrderLineDto(string Sku, string ProductName, decimal Quantity, decimal UnitPrice, decimal LineAmount);

public sealed record SalesOrderDto(
    Guid Id, string OrderNumber, Guid DistributorId, Guid OutletId, SalesOrderStatus Status,
    DateTime OrderDateUtc, decimal TotalAmount, string Currency, string? Notes,
    IReadOnlyList<SalesOrderLineDto> Lines,
    string? DistributorName = null, string? OutletName = null);

public sealed record CreateSalesOrderRequest(
    Guid DistributorId, Guid OutletId, string OrderNumber, string? Notes,
    IReadOnlyList<CreateSalesOrderLineRequest> Lines);

public sealed record CreateSalesOrderLineRequest(string Sku, string ProductName, decimal Quantity, decimal UnitPrice);

public sealed record AccessContextDto(
    Guid? UserId, Guid? TenantId, Guid? MembershipId, string? Email,
    IReadOnlyList<string> Roles, IReadOnlyList<string> Permissions, bool IsSuperAdmin,
    bool ScopeUnrestricted, IReadOnlyList<Guid> DistributorScopeIds, IReadOnlyList<string> RegionScopeCodes);

public sealed record SalesRouteDto(
    Guid Id, Guid DistributorId, string Code, string Name, string? RegionCode,
    Guid? AssignedSalesRepUserId, EntityStatus Status, IReadOnlyList<Guid> OutletIds,
    string? DistributorName = null);

public sealed record CreateSalesRouteRequest(
    Guid DistributorId, string Code, string Name, string? RegionCode,
    Guid? AssignedSalesRepUserId, IReadOnlyList<Guid>? OutletIds);

public sealed record UpdateSalesRouteRequest(
    string Name, string? RegionCode, Guid? AssignedSalesRepUserId, IReadOnlyList<Guid>? OutletIds);

public sealed record VisitDto(
    Guid Id, Guid DistributorId, Guid OutletId, Guid? SalesRouteId, Guid SalesRepUserId,
    DateTime PlannedAtUtc, DateTime? CheckInAtUtc, DateTime? CheckOutAtUtc,
    VisitStatus Status, string? Notes,
    string? DistributorName = null, string? OutletName = null);

public sealed record CreateVisitRequest(
    Guid DistributorId, Guid OutletId, Guid SalesRepUserId, DateTime PlannedAtUtc,
    Guid? SalesRouteId, string? Notes);

public sealed record VisitCheckInRequest(double? Latitude, double? Longitude);
public sealed record VisitCompleteRequest(string? Notes);

public sealed record InventoryBalanceDto(
    Guid Id, Guid DistributorId, string Sku, string ProductName,
    decimal OnHandQty, decimal ReservedQty, decimal AvailableQty, string Uom,
    string? DistributorName = null);

public sealed record UpsertInventoryRequest(
    Guid DistributorId, string Sku, string ProductName, decimal OnHandQty, string? Uom);

public sealed record AdjustInventoryRequest(decimal Delta);

public sealed record AuditEntryDto(
    Guid Id, Guid? ActorUserId, string Action, string ResourceType, string? ResourceId,
    string? DetailJson, DateTime CreatedAtUtc);

public sealed record AssignUserScopeRequest(
    Guid UserId, DataScopeType ScopeType, string? ScopeKey, Guid? ScopeEntityId, DateTime? ExpiresAtUtc);

public sealed record UserScopeDto(
    Guid Id, Guid UserId, DataScopeType ScopeType, string? ScopeKey, Guid? ScopeEntityId,
    bool IsActive, DateTime? ExpiresAtUtc);
