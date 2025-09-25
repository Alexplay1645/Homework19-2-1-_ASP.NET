using Homework19_2_1__ASP.NET.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Homework19_2_1__ASP.NET.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Review> Reviews => Set<Review>();

        internal async Task SaveChangesAsync()
        {
            throw new NotImplementedException();
        }
    }
}
