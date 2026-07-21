using Microsoft.EntityFrameworkCore;
using Sodfa.Api.Entities;

namespace Sodfa.Api.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<ApplicationUser> Users { get; set; }
}
