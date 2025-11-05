using DataServiceLayer;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Backend.Tests;

public class DatabaseConnectionTests
{
    private readonly string _connectionString = "Host=localhost;Database=imdb;Username=postgres;Password=Family@1";

    private ImdbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ImdbContext>()
            .UseNpgsql(_connectionString)
            .Options;
        return new ImdbContext(options);
    }

    [Fact]
    public void CanConnectToDatabase()
    {
        // Arrange & Act
        using var db = CreateContext();

        // Assert
        Assert.True(db.Database.CanConnect(), "Should be able to connect to PostgreSQL database");
    }

    [Fact]
    public void DatabaseHasTitlesTable()
    {
        // Arrange
        using var db = CreateContext();

        // Act & Assert
        Assert.True(db.Titles.Any(), "Titles table should have data");
    }

    [Fact]
    public void DatabaseHasPersonsTable()
    {
        // Arrange
        using var db = CreateContext();

        // Act & Assert
        Assert.True(db.Persons.Any(), "Persons table should have data");
    }

    [Fact]
    public void DatabaseHasUsersTable()
    {
        // Arrange
        using var db = CreateContext();

        // Act & Assert
        // Users table might be empty initially, but table should exist
        var users = db.Users.ToList();
        Assert.NotNull(users); // Just check if we can query the table
    }
}