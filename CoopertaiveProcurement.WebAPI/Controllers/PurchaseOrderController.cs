using CoopertaiveProcurement.Core.Models;
using CoopertaiveProcurement.Core.Services;
using CoopertaiveProcurement.WebAPI.Requests;
using Microsoft.AspNetCore.Mvc;

namespace CoopertaiveProcurement.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrdersController : ControllerBase
    {
        private readonly PurchaseOrderService _service;

        public PurchaseOrdersController(PurchaseOrderService service)
        {
            this._service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<PurchaseOrder> orders = await this._service.GetAllOrdersAsync();
            return Ok(orders);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
        {
            var items = request.Items.Select(i => new OrderItem
            {
                Name = i.Name,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
            }).ToList();

            PurchaseOrder createdOrder = await this._service.CreateOrderAsync(request.SupplierName, items);
            return this.CreatedAtAction(nameof(this.GetById), new { id = createdOrder.Id }, createdOrder);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            PurchaseOrder? order = await this._service.GetOrderByIdAsync(id);
            return order == null ? NotFound() : this.Ok(order);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await this._service.DeleteOrderAsync(id);
            return !deleted ? NotFound() : NoContent();
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusRequest request)
        {
            var updated = await this._service.UpdateOrderStatusAsync(id, request.Status);
            return !updated ? NotFound() : NoContent();
        }

        [HttpGet("total")]
        public async Task<IActionResult> GetTotal()
        {
            var total = await this._service.GetTotalProcurementAmountAsync();
            return Ok(new { totalAmount = total });
        }
    }
}
