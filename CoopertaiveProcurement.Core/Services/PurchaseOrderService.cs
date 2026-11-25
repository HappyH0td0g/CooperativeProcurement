using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.Core.Services
{
    public class PurchaseOrderService
    {
        private readonly IPurchaseOrderRepository _repository;

        public PurchaseOrderService(IPurchaseOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<PurchaseOrder>> GetAllOrdersAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<PurchaseOrder?> GetOrderByIdAsync(Guid id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<PurchaseOrder> CreateOrderAsync(string supplierName, List<OrderItem> items)
        {
            var order = new PurchaseOrder
            {
                SupplierName = supplierName,
                Items = items,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };

            await _repository.AddAsync(order);
            return order;
        }

        public async Task<bool> UpdateOrderStatusAsync(Guid id, OrderStatus status)
        {
            var order = await _repository.GetByIdAsync(id);
            if (order == null) return false;

            order.Status = status;
            await _repository.UpdateAsync(order);
            return true;
        }

        public async Task<bool> DeleteOrderAsync(Guid id)
        {
            var order = await _repository.GetByIdAsync(id);
            if (order == null) return false;

            await _repository.DeleteAsync(id);
            return true;
        }

        public async Task<decimal> GetTotalProcurementAmountAsync()
        {
            var orders = await _repository.GetAllAsync();
            return orders.Sum(o => o.TotalAmount);
        }
    }
}
