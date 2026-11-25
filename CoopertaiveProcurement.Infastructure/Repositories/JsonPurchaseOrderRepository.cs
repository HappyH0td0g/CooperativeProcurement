using System.Text.Json;
using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.Infrastructure.Repositories
{
    public class JsonPurchaseOrderRepository : IPurchaseOrderRepository
    {
        private readonly string _filePath = "orders.json";
        private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

        private async Task<List<PurchaseOrder>> ReadFromFileAsync()
        {
            if (!File.Exists(_filePath))
            {
                return new List<PurchaseOrder>();
            }

            var json = await File.ReadAllTextAsync(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<PurchaseOrder>();
            }

            return JsonSerializer.Deserialize<List<PurchaseOrder>>(json) ?? new List<PurchaseOrder>();
        }

        private async Task WriteToFileAsync(List<PurchaseOrder> orders)
        {
            var json = JsonSerializer.Serialize(orders, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<List<PurchaseOrder>> GetAllAsync()
        {
            return await ReadFromFileAsync();
        }

        public async Task<PurchaseOrder?> GetByIdAsync(Guid id)
        {
            var orders = await ReadFromFileAsync();
            return orders.FirstOrDefault(o => o.Id == id);
        }

        public async Task AddAsync(PurchaseOrder order)
        {
            var orders = await ReadFromFileAsync();
            orders.Add(order);
            await WriteToFileAsync(orders);
        }

        public async Task UpdateAsync(PurchaseOrder order)
        {
            var orders = await ReadFromFileAsync();
            var index = orders.FindIndex(o => o.Id == order.Id);
            if (index != -1)
            {
                orders[index] = order;
                await WriteToFileAsync(orders);
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var orders = await ReadFromFileAsync();
            var order = orders.FirstOrDefault(o => o.Id == id);
            if (order != null)
            {
                orders.Remove(order);
                await WriteToFileAsync(orders);
            }
        }
    }
}
