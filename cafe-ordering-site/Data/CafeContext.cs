using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using cafe_ordering_site.Models;

namespace cafe_ordering_site.Data
{
    public class CafeContext : IdentityDbContext<IdentityUser>
    {

        public CafeContext(DbContextOptions<CafeContext>options) : base(options) { }

        public DbSet<MenuItem> MenuItems { get; set; }
    }


}
