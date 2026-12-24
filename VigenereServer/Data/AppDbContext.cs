using Microsoft.EntityFrameworkCore;
using VigenereServer.Models;

namespace VigenereServer.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<User> Users => Set<User>();
}