using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Services;
using CooperativeProcurement.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрация зависимостей слоев Core и Infrastructure
builder.Services.AddScoped<IPurchaseOrderRepository, JsonPurchaseOrderRepository>();
builder.Services.AddScoped<PurchaseOrderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
