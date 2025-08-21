using HR4Us.api.Dtos;
using HR4Us.api.Models;

namespace HR4Us.api.Mappings.Customer;

public static class CustomerMapping
{
    /// <summary>
    /// Maps a CustomerTableDto to a TblCustomer entity.
    /// </summary>
    /// <param name="customerTableDto"></param>
    /// <returns></returns>
    public static TblCustomer MappingToTblCustomer(this CustomerTableDto customerTableDto)
    {
        if (customerTableDto is null)
        {
            throw new ArgumentNullException(nameof(customerTableDto), "CustomerTableDto cannot be null");
        }
        else
        {
            return new TblCustomer
            {
                Code = customerTableDto.Code,
                Name = customerTableDto.Name,
                CreditLimit = customerTableDto.CreditLimit,
                Email = customerTableDto.Email,
                Phone = customerTableDto.Phone,
                IsActive = customerTableDto.IsActive,
            };
        }
    }

    /// <summary>
    /// Maps a list of CustomerTableDto to a list of TblCustomer entities.
    /// </summary>
    /// <param name="customerTableDtos"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public static List<TblCustomer> MappingToListOfTblCustomer(this List<CustomerTableDto> customerTableDtos)
    {
        if (customerTableDtos is null || customerTableDtos.Count == 0)
        {
            throw new ArgumentNullException(nameof(customerTableDtos), "List of CustomerTableDto cannot be null or empty");
        }
        else
        {
            return customerTableDtos.Select(x => x.MappingToTblCustomer()).ToList();
        }
    }

    /// <summary>
    /// Maps a TblCustomer to a CustomerTableDto entity.
    /// </summary>
    /// <param name="tblCustomer"></param>
    /// <returns></returns>
    public static CustomerTableDto MappingToCustomerTable(this TblCustomer tblCustomer)
    {
        if (tblCustomer is null)
        {
            throw new ArgumentNullException(nameof(tblCustomer), "TblCustomer cannot be null");
        }
        else
        {
            return new CustomerTableDto
            {
                Code = tblCustomer.Code,
                Name = tblCustomer.Name,
                CreditLimit = tblCustomer.CreditLimit,
                Email = tblCustomer.Email,
                Phone = tblCustomer.Phone,
                IsActive = tblCustomer.IsActive ?? false,
                StatusCode = tblCustomer.IsActive == true ? "Success" : "Failure"
            };
        }
    }

    /// <summary>
    /// Maps a list of TblCustomer to list of CustomerTableDto.
    /// </summary>
    /// <param name="tblCustomers"></param>
    /// <returns></returns>
    public static List<CustomerTableDto> MappingToListOfCustomerTable(this List<TblCustomer> tblCustomers)
    {
        if (tblCustomers is null || tblCustomers.Count == 0)
        {
            throw new ArgumentNullException(nameof(tblCustomers), "List of TblCustomer cannot be null or empty");
        }
        else{
            return tblCustomers.Select(x => x.MappingToCustomerTable()).ToList();
        }
    }
}
