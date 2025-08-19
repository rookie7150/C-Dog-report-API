using Microsoft.EntityFrameworkCore;
using FindDogApi.Models;

namespace FindDogApi.Data
{
    public class FindDogDbContext : DbContext
    {
        public DbSet<Dog> Dogs { get; set; }

        public FindDogDbContext(DbContextOptions<FindDogDbContext> options)
            : base(options)
        {
        }

        

    }
}

