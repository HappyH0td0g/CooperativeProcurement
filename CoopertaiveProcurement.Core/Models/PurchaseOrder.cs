namespace CoopertaiveProcurement.Core.Models
{
    public class PurchaseOrder
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string SupplierName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public List<OrderItem> Items { get; set; } = [];
        public decimal TotalAmount => Items.Sum(item => item.TotalPrice);
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(SupplierName)
                   && Items != null
                   && Items.Count > 0
                   && Items.All(i => i.Quantity > 0 && i.UnitPrice >= 0);
        }
    }
}
