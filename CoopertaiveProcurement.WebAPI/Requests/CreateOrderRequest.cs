namespace CooperativeProcurement.WebAPI.Requests
{
    public class CreateOrderRequest
    {
        public string SupplierName { get; set; } = string.Empty;
        public List<OrderItemRequest> Items { get; set; } = new();
    }

    public class OrderItemRequest
    {
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
