using Domain.Interfaces;
using Infrastructure.Services;
using MassTransit;
using Infrastructure.Messaging.Configurations;
using Infrastructure.Messaging.Consumers;
using Infrastructure.Data.Interfaces;
using Infrastructure.Data.Repositories;
using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

Console.WriteLine("ConnectionString: " + connectionString);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 0, 43))
    ));

#region Interfaces
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IPagamentoRepository, PagamentoRepository>();
#endregion

#region RABBIT MQ
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<PaymentConfirmedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        MassTransitConfiguration.Configure(context, cfg);
    });
});
#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

