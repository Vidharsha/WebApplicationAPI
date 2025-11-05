using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WebApplicationAPI.Models;
namespace WebApplicationAPI.Data
   
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options): base(options)
        {

        }
        public DbSet<User> Users { get; set; }


    }
}
