namespace Agency.Shared.Contracts.Common;

public class BaseResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static BaseResponse<T> SuccessResult(T data, string? message = null)
    {
        return new BaseResponse<T>
        {
            Success = true,
            Data = data,
            Message = message
        };
    }

    public static BaseResponse<T> ErrorResult(string message, List<string>? errors = null)
    {
        return new BaseResponse<T>
        {
            Success = false,
            Message = message,
            Errors = errors
        };
    }
}

public class BaseResponse : BaseResponse<object>
{
    public static BaseResponse SuccessResult(string? message = null)
    {
        return new BaseResponse
        {
            Success = true,
            Message = message
        };
    }

    public static new BaseResponse ErrorResult(string message, List<string>? errors = null)
    {
        return new BaseResponse
        {
            Success = false,
            Message = message,
            Errors = errors
        };
    }
}

public class PagedResponse<T> : BaseResponse<IEnumerable<T>>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }

    public static PagedResponse<T> SuccessResult(IEnumerable<T> data, int pageNumber, int pageSize, int totalRecords)
    {
        return new PagedResponse<T>
        {
            Success = true,
            Data = data,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize)
        };
    }
}
