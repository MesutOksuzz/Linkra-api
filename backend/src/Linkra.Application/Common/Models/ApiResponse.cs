namespace Linkra.Application.Common.Models;

public class ApiResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public DateTime ServerDate { get; set; } = DateTime.UtcNow;
    public Guid ReferenceNo { get; set; } = Guid.NewGuid();

    public ApiResponse(string? message = null)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            Success = true;
        }
        else
        {
            Success = false;
            Message = message;
        }
    }
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Response { get; set; }
    public DateTime ServerDate { get; set; } = DateTime.UtcNow;
    public Guid ReferenceNo { get; set; } = Guid.NewGuid();

    public ApiResponse(T data)
    {
        Success = true;
        Response = data;
        Message = "Success";
    }

    public ApiResponse(string message)
    {
        Success = false;
        Response = default;
        Message = message;
    }
}