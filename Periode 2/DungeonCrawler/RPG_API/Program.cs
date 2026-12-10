namespace Game.Features;

using Game.Api.Services;
using Game.Domain;
using Microsoft.EntityFrameworkCore;
public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        ConfigureServices(builder);

        var app = builder.Build();
        Configure(app);

        app.Run();
    }

    private static void Configure(WebApplication app)
    {
        app.MapControllers();
    }

private static void ConfigureServices(WebApplicationBuilder builder)
{
    var connectionString = builder.Configuration
        .GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("DefaultConnection ontbreekt.");

    builder.Services.AddDbContext<GameDbContext>(options =>
    {
        options.UseLazyLoadingProxies();
        options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    });

    builder.Services.AddScoped<GameService>();
    builder.Services.AddControllers();
}
}