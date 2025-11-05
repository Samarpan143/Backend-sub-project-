using Microsoft.EntityFrameworkCore;
using DataServiceLayer;

namespace Backend.Tests;

public class TestDatabaseFixture
{
    private const string ConnectionString = "Host=localhost;Database=imdb;Username=postgres;Password=Family@1";

    public IDataService CreateDataService()
    {
        var options = new DbContextOptionsBuilder<ImdbContext>()
            .UseNpgsql(ConnectionString)
            .Options;
        var context = new ImdbContext(options);
        return new DataService(context);
    }

    public ImdbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ImdbContext>()
            .UseNpgsql(ConnectionString)
            .Options;
        return new ImdbContext(options);
    }

    public void Initialize()
    {
        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    public void Cleanup()
    {
        using var context = CreateContext();
        context.Database.EnsureDeleted();
    }
}