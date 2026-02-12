using Application.Activities.Queries;
using Application.Core;
using Microsoft.EntityFrameworkCore;
using Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddAutoMapper(typeof(MappingProfiles).Assembly);

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddCors();
builder.Services.AddMediatR(x => x.RegisterServicesFromAssemblyContaining<GetActivityList.Handler>());

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod()
.WithOrigins("http://localhost:3000", "https://localhost:3000"));

app.MapControllers();

// --- MIGRATION AND SEEDING SECTION ---
using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;

try
{
    Console.WriteLine("---------------------------------------------");
    Console.WriteLine("--- 1. STARTING DATABASE MIGRATION...     ---");
    var context = services.GetRequiredService<AppDbContext>();
    
    await context.Database.MigrateAsync();
    Console.WriteLine("--- 2. MIGRATION COMPLETE.                ---");
    
    Console.WriteLine("--- 3. STARTING SEED DATA...              ---");
    await DbInitializer.SeedData(context);
    Console.WriteLine("--- 4. SEED DATA COMPLETE.                ---");
    Console.WriteLine("---------------------------------------------");
}
catch (Exception ex)
{
    Console.WriteLine("---------------------------------------------");
    Console.WriteLine($"--- ERROR: {ex.Message}");
    Console.WriteLine("---------------------------------------------");
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occured during migration");
}
// -------------------------------------

app.Run();