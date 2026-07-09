using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PixelArt.Auth.Infra.Identity;

namespace PixelArt.Auth.Infra
{
    public class AuthDbContext : IdentityDbContext<UserApplication, IdentityRole<Guid>, Guid>
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
        }
    }
}
