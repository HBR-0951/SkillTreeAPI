using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Serilog;
using SkillTreeAPI.Core.Repositories;
using SkillTreeAPI.Core.Repositories.DbContexts;
using SkillTreeAPI.Core.Services;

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
    builder.Services.AddSingleton<IMarkdownService, MarkdownService>();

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
            app.Logger.LogWarning("Skills table is empty. Call POST /api/skills/mgmt/mockData to insert mock data.");
        }

        if (!await db.Notes.AnyAsync())
        {
            app.Logger.LogWarning("Notes table is empty. Call POST /api/notes/mgmt/mockData to insert mock data.");
        }
    }

    app.UseHttpsRedirection();

    app.MapControllers();

    app.Run();
}
catch (Exception ex) when (ex is not Microsoft.Extensions.Hosting.HostAbortedException)
{
    // HostAbortedException is how `dotnet ef` design-time tooling deliberately stops the host
    // after inspecting DbContext config — not a real crash, so it's excluded here.
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
