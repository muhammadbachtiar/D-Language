namespace MyApp.Base;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public object? Errors { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static ApiResponse<T> SuccessResult(T? data, string message = "Success")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    public static ApiResponse<T> ErrorResult(string message, object? errors = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Errors = errors
        };
    }
}

public class PagedResponse<T> : ApiResponse<T>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
    public bool HasNextPage { get; set; }
    public bool HasPreviousPage { get; set; }
    public static PagedResponse<IEnumerable<TData>> Create<TData>(
        IEnumerable<TData> data,
        int pageNumber,
        int pageSize,
        int totalRecords)
    {
        var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

        return new PagedResponse<IEnumerable<TData>>
        {
            Success = true,
            Data = data,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages,
            HasNextPage = pageNumber < totalPages,
            HasPreviousPage = pageNumber > 1
        };
    }
}

public class PaginationParameters
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public PaginationParameters()
    {
        PageNumber = 1;
        PageSize = 10;
    }
    public PaginationParameters(int pageNumber, int pageSize)
    {
        PageNumber = pageNumber < 1 ? 1 : pageNumber;
        PageSize = pageSize > 50 ? 50 : pageSize; // Limit max page size
    }
}

public class BasicFilterParameters
{
    public string? SearchTerm { get; set; } 
}

public class CategoryFilterParameters : BasicFilterParameters
{
    public bool? IsActive { get; set; }
}

public class CourseFilterParameters : BasicFilterParameters
{
    // Filtering
    public bool? IsActive { get; set; }
    public string? Title { get; set; }
    public string? Category { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    // Sorting
    public string? SortBy { get; set; } // contoh: "Title", "Price", "CreatedAt"
    public bool SortDescending { get; set; } = false;

}
