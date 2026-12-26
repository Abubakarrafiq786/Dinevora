using DInevora.Entities.Entities;
using Microsoft.AspNetCore.Identity;
namespace Dinevora.Data;
// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public int? RestaurantId { get; set; }
    public Restaurant? Restaurant { get; set; }

    // "Owner", "Kitchen", "SuperAdmin"
    public string? Role { get; set; }
}
