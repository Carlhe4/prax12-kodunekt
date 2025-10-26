using ITB2203Application.Models;
using Microsoft.EntityFrameworkCore;

namespace ITB2203Application;

public class DataContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<TestEntity> TestEntities { get; set; }
}
