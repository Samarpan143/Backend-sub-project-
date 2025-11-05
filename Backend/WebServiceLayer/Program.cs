using DataServiceLayer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register DbContext with connection string
builder.Services.AddDbContext<ImdbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrEmpty(connectionString))
    {
        connectionString = "Host=localhost;Database=imdb;Username=postgres;Password=Family@1";
    }
    options.UseNpgsql(connectionString);
});

// Register DataService
builder.Services.AddScoped<IDataService, DataService>();

var app = builder.Build();

// 🚨 ADD DEBUG MIDDLEWARE HERE - RIGHT AFTER app = builder.Build()
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"🚨 API ERROR: {ex.Message}");
        Console.WriteLine($"📝 Stack: {ex.StackTrace}");
        if (ex.InnerException != null)
        {
            Console.WriteLine($"🔍 Inner: {ex.InnerException.Message}");
        }
        throw;
    }
});

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

// Custom authentication middleware
app.Use(async (context, next) =>
{
    var userName = context.Request.Headers.Authorization.FirstOrDefault();

    if (!string.IsNullOrEmpty(userName))
    {
        var dataService = context.RequestServices.GetRequiredService<IDataService>();
        var user = dataService.GetUser(userName);
        if (user != null)
        {
            context.Items["User"] = user;
        }
    }

    await next();
});

app.MapControllers();
app.Urls.Add("https://localhost:7000");
app.Run();

// This line enables WebApplicationFactory for testing
public partial class Program { }