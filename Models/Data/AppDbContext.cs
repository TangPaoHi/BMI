using Microsoft.EntityFrameworkCore;
using BMI.Models;

namespace BMI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<BmiRecord> BmiRecords { get; set; }
}