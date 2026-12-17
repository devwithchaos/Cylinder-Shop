using Microsoft.EntityFrameworkCore;
using CylinderShop.Data;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("CylinderShopContext") ?? throw new InvalidOperationException("Connection string 'CylinderShopContext' not found.");

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Local DB Connection
builder.Services.AddDbContext<CylinderShopContext>(options => options.UseSqlite(@"Data Source=Database/CylinderShop.db;Mode=ReadWrite"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDefaultFiles();
    app.UseStaticFiles();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
