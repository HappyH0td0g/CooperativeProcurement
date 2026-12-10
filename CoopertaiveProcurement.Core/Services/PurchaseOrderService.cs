using CoopertaiveProcurement.Core.Interfaces;
using CoopertaiveProcurement.Core.Models;

namespace CoopertaiveProcurement.Core.Services
{
    public class PurchaseOrderService
    {
        private readonly IPurchaseOrderRepository _repository;

        public PurchaseOrderService(IPurchaseOrderRepository repository)
        {
            this._repository = repository;
        }

        public async Task<List<PurchaseOrder>> GetAllOrdersAsync()
        {
            return await this._repository.GetAllAsync();
        }

        public async Task<PurchaseOrder?> GetOrderByIdAsync(Guid id)
        {
            return await this._repository.GetByIdAsync(id);
        }

        public async Task<PurchaseOrder> CreateOrderAsync(string supplierName, List<OrderItem> items)
        {
            if (string.IsNullOrWhiteSpace(supplierName))
            {
                throw new ArgumentException("Имя поставщика не может быть пустым.", nameof(supplierName));
            }

            if (items == null || items.Count == 0)
            {
                throw new ArgumentException("Список позиций заказа не может быть пустым.", nameof(items));
            }

            PurchaseOrder order = new()
            {
                SupplierName = supplierName,
                Items = items,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
            };

            await this._repository.AddAsync(order);
            return order;
        }

        public async Task<bool> UpdateOrderStatusAsync(Guid id, OrderStatus status)
        {
            var order = await this._repository.GetByIdAsync(id);
            if (order == null)
            {
                return false;
            }

            order.Status = status;
            await this._repository.UpdateAsync(order);
            return true;
        }

        public async Task<bool> DeleteOrderAsync(Guid id)
        {
            var order = await this._repository.GetByIdAsync(id);
            if (order == null)
            {
                return false;
            }

            await this._repository.DeleteAsync(id);
            return true;
        }

        public async Task<decimal> GetTotalProcurementAmountAsync()
        {
            var orders = await this._repository.GetAllAsync();
            return orders.Sum(o => o.TotalAmount);
        }
    }
}
