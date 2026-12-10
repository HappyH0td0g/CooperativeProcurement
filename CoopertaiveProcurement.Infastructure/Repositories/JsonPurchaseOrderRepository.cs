using System.Text.Json;
using CoopertaiveProcurement.Core.Interfaces;
using CoopertaiveProcurement.Core.Models;

namespace CoopertaiveProcurement.Infastructure.Repositories
{
    public class JsonPurchaseOrderRepository : IPurchaseOrderRepository
    {
        private readonly string _filePath = "orders.json";
        private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

        public async Task<List<PurchaseOrder>> GetAllAsync()
        {
            return await ReadFromFileAsync();
        }

        public async Task<PurchaseOrder?> GetByIdAsync(Guid id)
        {
            List<PurchaseOrder> orders = await ReadFromFileAsync();
            return orders.FirstOrDefault(o => o.Id == id);
        }

        public async Task AddAsync(PurchaseOrder order)
        {
            List<PurchaseOrder> orders = await ReadFromFileAsync();
            orders.Add(order);
            await WriteToFileAsync(orders);
        }

        public async Task UpdateAsync(PurchaseOrder order)
        {
            List<PurchaseOrder> orders = await ReadFromFileAsync();
            int index = orders.FindIndex(o => o.Id == order.Id);
            if (index != -1)
            {
                orders[index] = order;
                await WriteToFileAsync(orders);
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            List<PurchaseOrder> orders = await ReadFromFileAsync();
            var order = orders.FirstOrDefault(o => o.Id == id);
            if (order != null)
            {
                _ = orders.Remove(order);
                await WriteToFileAsync(orders);
            }
        }

        private async Task<List<PurchaseOrder>> ReadFromFileAsync()
        {
            if (!File.Exists(this._filePath))
            {
                return [];
            }

            string json = await File.ReadAllTextAsync(this._filePath);
            return string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<PurchaseOrder>>(json) ?? [];
        }

        private async Task WriteToFileAsync(List<PurchaseOrder> orders)
        {
            string json = JsonSerializer.Serialize(orders, this._jsonOptions);
            await File.WriteAllTextAsync(this._filePath, json);
        }

        public void CreateAsync(PurchaseOrder purchaseOrder) => throw new NotImplementedException();
    }
}
