using CoopertaiveProcurement.Core.Interfaces;
using CoopertaiveProcurement.Core.Services;
using CoopertaiveProcurement.Infastructure.Repositories;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрация зависимостей слоев Core и Infrastructure
builder.Services.AddScoped<IPurchaseOrderRepository, JsonPurchaseOrderRepository>();
builder.Services.AddScoped<PurchaseOrderService>();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    _ = app.UseSwagger();
    _ = app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();

