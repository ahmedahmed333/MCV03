using MCV03.Entities;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace MCV03.Data
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {


        }

        public DbSet<Plan> Plans { get; set; }
    }
}
