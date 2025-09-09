using Microsoft.EntityFrameworkCore;
using authentication_demo.Models;

namespace authentication_demo.Data
{
    public class LoginContext : DbContext
    {
        public LoginContext(DbContextOptions<LoginContext> options)
            : base(options) { }

        public DbSet<LoginModel> Users { get; set; }
    }
}