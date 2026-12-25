using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class DinevoraContext(DbContextOptions<DinevoraContext> options) : IdentityDbContext<Dinevora.Data.ApplicationUser>(options)
{
}
