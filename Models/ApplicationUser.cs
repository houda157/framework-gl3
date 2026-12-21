using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AspCoreFirstApp.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(100)]
    public string? City { get; set; }

    public int? CustomerId { get; set; }
}
