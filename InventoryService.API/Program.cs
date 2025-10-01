using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using StreamCart.Core.Interfaces.Kafka;
using StreamCart.Infrastructure.Database;
using StreamCart.Infrastructure.Kafka;
using StreamCart.Infrastructure.Database.DatabaseContextFactory;
using StreamCart.Inventory.API.HostedService;
using StreamCart.Infrastructure.Configurations;
using StreamCart.Core.Interfaces.Handler;
using StreamCart.Core.Events;
using StreamCart.Application.Handlers;
using StreamCart.Core.Interfaces.Repositories;
using StreamCart.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<KafkaSettings>(builder.Configuration.GetSection("KafkaSettings"));

builder.Services.AddSingleton<IKafkaConsumer, KafkaConsumer>();
builder.Services.AddHostedService<InventoryConsumerService>();


Action<DbContextOptionsBuilder> dbContextOptionsBuilder = (options => options.UseSqlServer(builder.Configuration.GetConnectionString("InventoryDatabase")));

builder.Services.AddDbContext<InventoryDbContext>(dbContextOptionsBuilder);

builder.Services.AddSingleton<DatabaseContextFactory<InventoryDbContext>>(sp =>
    new DatabaseContextFactory<InventoryDbContext>(
        options => new InventoryDbContext(options),
        dbContextOptionsBuilder));

builder.Services.AddScoped<IEventHandler<OrderCreatedEvent>, OrderCreatedEventHandler>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
