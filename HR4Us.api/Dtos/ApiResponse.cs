using HR4Us.api.Services.CustomerServices;

namespace HR4Us.api.Dtos;

public class ApiResponse<T> where T : IApiResponseBehaviour
{
    public bool IsSuccess { get; set; } = false;
    public T? ResultData { get; set; }
    public string? Message { get; set; }
    public int StatusCode { get; set; }
}

public class ApiListResponse<T> where T : IApiResponseBehaviour
{
    public bool IsSuccess { get; set; } = false;
    public List<T>? ResultData { get; set; }
    public string? Message { get; set; }
    public int StatusCode { get; set; }
}

public class ApiResponse
{
    public bool IsSuccess { get; set; } = false;
    public string? Message { get; set; }
    public int StatusCode { get; set; }
}
