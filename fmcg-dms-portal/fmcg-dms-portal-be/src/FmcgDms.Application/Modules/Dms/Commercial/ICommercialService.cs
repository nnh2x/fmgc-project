using FmcgDms.Application.Common.Models;

namespace FmcgDms.Application.Modules.Dms.Commercial;

public sealed record SellTxnDto(Guid Id, string Direction, Guid DistributorId, Guid? OutletId, string DocumentNo,
    DateTime DocumentDateUtc, string Sku, string ProductName, decimal Quantity, string Uom, decimal? UnitPrice,
    string? DistributorName = null, string? OutletName = null);

public sealed record CreateSellTxnRequest(string Direction, Guid DistributorId, string DocumentNo, DateTime DocumentDateUtc,
    string Sku, string ProductName, decimal Quantity, Guid? OutletId = null, string? Uom = null, decimal? UnitPrice = null,
    string? Source = null, string? ExternalRef = null);

public sealed record SalesTargetDto(Guid Id, string Period, string Metric, decimal TargetValue, decimal ActualValue,
    decimal AchievementRate, Guid? DistributorId, Guid? SalesRepUserId, string? SkuOrCategory,
    string? DistributorName = null);

public sealed record CreateSalesTargetRequest(string Period, decimal TargetValue, string Metric = "REVENUE",
    Guid? DistributorId = null, Guid? SalesRepUserId = null, string? SkuOrCategory = null);

public sealed record SetActualRequest(decimal ActualValue);

public sealed record CreditLimitDto(Guid Id, Guid DistributorId, decimal LimitAmount, decimal OutstandingAmount,
    decimal Available, string Currency, string? DistributorName = null);

public sealed record UpsertCreditRequest(Guid DistributorId, decimal LimitAmount, decimal? OutstandingAmount = null, string? Currency = null);

public sealed record ReturnDto(Guid Id, string ReturnNumber, Guid DistributorId, Guid? OutletId, Guid? SalesOrderId,
    string Reason, string Status, string Sku, decimal Quantity, string? Notes,
    string? DistributorName = null, string? OutletName = null);

public sealed record CreateReturnRequest(Guid DistributorId, string ReturnNumber, string Reason, string Sku, decimal Quantity,
    Guid? OutletId = null, Guid? SalesOrderId = null, string? Notes = null);

public interface ICommercialService
{
    Task<PagedResult<SellTxnDto>> ListSellAsync(string? direction, Guid? distributorId, int page, int pageSize, CancellationToken ct = default);
    Task<SellTxnDto> CreateSellAsync(CreateSellTxnRequest request, CancellationToken ct = default);
    Task<PagedResult<SalesTargetDto>> ListTargetsAsync(string? period, Guid? distributorId, int page, int pageSize, CancellationToken ct = default);
    Task<SalesTargetDto> CreateTargetAsync(CreateSalesTargetRequest request, CancellationToken ct = default);
    Task<SalesTargetDto> SetTargetActualAsync(Guid id, SetActualRequest request, CancellationToken ct = default);
    Task<CreditLimitDto?> GetCreditAsync(Guid distributorId, CancellationToken ct = default);
    Task<PagedResult<CreditLimitDto>> ListCreditsAsync(Guid? distributorId, int page, int pageSize, CancellationToken ct = default);
    Task<CreditLimitDto> UpsertCreditAsync(UpsertCreditRequest request, CancellationToken ct = default);
    Task<PagedResult<ReturnDto>> ListReturnsAsync(Guid? distributorId, int page, int pageSize, CancellationToken ct = default);
    Task<ReturnDto> CreateReturnAsync(CreateReturnRequest request, CancellationToken ct = default);
    Task<ReturnDto> SubmitReturnAsync(Guid id, CancellationToken ct = default);
    Task<ReturnDto> ApproveReturnAsync(Guid id, CancellationToken ct = default);
}
