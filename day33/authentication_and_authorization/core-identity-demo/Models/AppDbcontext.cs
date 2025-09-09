using A MicrosoftAspNetCoreIdentityManagement.Models;

using Microsoft.AspNetCore.Identity.EntityFramework Core;

using Microsoft.EntityFrameworkCore;

namespace A MicrosoftAspNetCoreIdentityManagement.Data

{


    public class AppDbContext : IdentityDbContext<AppUser>
    { public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }



        public DbSet<Profile> Profiles { get; set; }

        public DbSet<ProfileBadge> ProfileBadges { get; set; }

        public DbSet<Badges> badges { get; set; }

        public DbSet<DeactivatedProfile> DeactivatedProfiles { get; set; }

    }
}
