using Cronycal.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cronycal.Data;

public class CronycalContext : DbContext
{
    public DbSet<Book> Books => Set<Book>();

    public CronycalContext(DbContextOptions<CronycalContext> options)
        : base(options) { }
}
