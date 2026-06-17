using Marketplace.Application.Interfaces;
using Marketplace.Application.Validators;
using Marketplace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;




var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=marketplace.db"));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IJobOfferValidator, JobOfferValidator>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Run seeder (no-op if DB already has >= 500 customers)
using var scope = app.Services.CreateScope();
try
{
    // ensure database schema exists
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await ctx.Database.MigrateAsync();

    await DatabaseSeeder.SeedAsync(scope.ServiceProvider, totalCustomers: 500, totalContractors: 50);
    Console.WriteLine("Seeding finished.");
}
catch (Exception ex)
{
    Console.Error.WriteLine("Seeder failed: " + ex);
    // rethrow if you want the host to fail
    throw;
}

app.Run();
