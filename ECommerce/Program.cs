using ECommerce.EntityFramework;
using ECommerce.Services.Implementations;
using ECommerce.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionStringToDatabase = builder.Configuration.GetConnectionString("ConnectionStringToDatabase");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionStringToDatabase));

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
