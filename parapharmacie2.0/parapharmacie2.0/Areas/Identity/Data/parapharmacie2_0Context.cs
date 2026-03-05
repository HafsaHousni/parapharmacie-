using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace parapharmacie2._0.Data
{
    public class parapharmacie2_0Context
        : IdentityDbContext<IdentityUser>
    {
        public parapharmacie2_0Context(
            DbContextOptions<parapharmacie2_0Context> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Personnalisation Identity si nécessaire
        }
    }
}
