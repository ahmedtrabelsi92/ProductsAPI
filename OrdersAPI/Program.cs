using Microsoft.EntityFrameworkCore;
using OrdersAPI.Data;
using OrdersAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<OrdersContext>(options =>
    options.UseInMemoryDatabase("OrdersDb"));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrdersContext>();
    db.Database.EnsureCreated();
    if (!db.Orders.Any())
    {
        db.Orders.AddRange(
            new Orders { Id = 1, ProductId = 1, Quantity = 2, OrderDate = DateTime.UtcNow.AddDays(-2) },
            new Orders { Id = 2, ProductId = 2, Quantity = 5, OrderDate = DateTime.UtcNow.AddDays(-1) }
        );
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

