
using HR4Us.api.Services.CustomerServices;

namespace HR4Us.api.Dtos;

public class CustomerTableDto : IApiResponseBehaviour
{
    public string? Code { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public decimal? CreditLimit { get; set; }

    public bool? IsActive { get; set; }

    public string? StatusCode { get; set; }
}
