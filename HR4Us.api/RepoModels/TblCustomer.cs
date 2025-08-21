using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HR4Us.api.Models;

[Table("tbl_Customer")]
public class TblCustomer
{
    [Key]
    [Required]
    public string Code { get; set; }

    [Unicode(false)]
    public string? Name { get; set; }

    [Unicode(false)]
    public string? Email { get; set; }

    [Unicode(false)]
    public string? Phone { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CreditLimit { get; set; }

    public bool? IsActive { get; set; }

    public int? Taxcode { get; set; }
}
