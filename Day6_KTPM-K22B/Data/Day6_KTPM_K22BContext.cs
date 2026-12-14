using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

    public class Day6_KTPM_K22BContext(DbContextOptions<Day6_KTPM_K22BContext> options)
        : IdentityDbContext<IdentityUser, IdentityRole, string>(options)
    {
        public DbSet<Day6_KTPM_K22B.Models.Product> Product { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
