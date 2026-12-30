namespace Authentication.Application.Common.Models;

public sealed class ApiResponse<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public string? Message { get; init; }
    public IReadOnlyList<ApiError>? Errors { get; init; }
    public string? TraceId { get; init; }

    public static ApiResponse<T> Ok(T data, string? message = null, string? traceId = null) => new()
    {
        Success = true,
        Data = data,
        Message = message,
        TraceId = traceId
    };

    public static ApiResponse<T> Fail(string message, IEnumerable<ApiError>? errors = null, string? traceId = null) => new()
    {
        Success = false,
        Message = message,
        Errors = errors?.ToList(),
        TraceId = traceId
    };
}

public sealed class ApiError
{
    public string Code { get; init; } = null!;
    public string Message { get; init; } = null!;
    public string? Field { get; init; }

    public static ApiError Create(string code, string message, string? field = null) => new()
    {
        Code = code,
        Message = message,
        Field = field
    };
}

public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public long TotalCount { get; init; }
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasNext => Page < TotalPages;
    public bool HasPrevious => Page > 1;
}
