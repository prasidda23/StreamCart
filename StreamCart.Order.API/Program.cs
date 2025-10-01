using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using StreamCart.Order.API.Configuarations;
using StreamCart.Order.API.GlobalException;
using StreamCart.Application.Logic;
using StreamCart.Core.Interfaces.Kafka;
using StreamCart.Core.Interfaces.Repositories;
using StreamCart.Infrastructure.Configurations;
using StreamCart.Infrastructure.Database;
using StreamCart.Infrastructure.Kafka;
using StreamCart.Infrastructure.Repositories;
using System.Globalization;
using StreamCart.Infrastructure.Database.DatabaseContextFactory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<KafkaSettings>(builder.Configuration.GetSection("KafkaSettings"));

builder.Services.AddSingleton<IKafkaProducer, KafkaProducer>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<CreateOrderLogic>();


Action<DbContextOptionsBuilder> dbContextOptionsBuilder = (options => options.UseSqlServer(builder.Configuration.GetConnectionString("OrderDatabase")));

builder.Services.AddDbContext<OrderDbContext>(dbContextOptionsBuilder);

builder.Services.AddSingleton<DatabaseContextFactory<OrderDbContext>>(sp =>
    new DatabaseContextFactory<OrderDbContext>(
        options => new OrderDbContext(options),
        dbContextOptionsBuilder));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "StreamCart.Order API",
        Version = "v1",
        Description = "API for creating and managing orders in StreamCart",
        Contact = new OpenApiContact
        {
            Name = "Prasidda Hegde",
            Email = "hegdeprasidh6@gmail.com"
        },

    });
});

CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "StreamCart API V1");
        c.RoutePrefix = string.Empty; // Swagger UI at root URL
    });
}

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
