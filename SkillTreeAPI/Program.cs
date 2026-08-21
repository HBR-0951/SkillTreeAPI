using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Serilog;
using SkillTreeAPI.Core.Repositories;
using SkillTreeAPI.Core.Repositories.DbContexts;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services));

    // Add services to the container.
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
    builder.Services.AddControllers().AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
    });
    builder.Services.AddDbContext<SkillTreeDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
    builder.Services.AddScoped<ISkillTreeRepo, SkillTreeRepo>();

    var app = builder.Build();

    app.UseSerilogRequestLogging();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
        app.MapGet("/", () => Results.Redirect("/swagger"));

        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SkillTreeDbContext>();
        if (!await db.Skills.AnyAsync())
        {
            app.Logger.LogWarning("Skills table is empty. Call POST /api/skills/mockData to insert mock data.");
        }
    }

    app.UseHttpsRedirection();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
