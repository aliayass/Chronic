using Chronic.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Chronic.Tests;

internal static class TestDbContextFactory
{
    /// <summary>Creates a context backed by a fresh, isolated in-memory database.</summary>
    public static ApplicationDbContext Create()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }
}
