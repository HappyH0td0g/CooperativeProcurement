using FluentAssertions;
using Moq;
using Xunit;
using CoopertaiveProcurement.Core.Interfaces;
using CoopertaiveProcurement.Core.Models;
using CoopertaiveProcurement.Core.Services;

namespace CooperativeProcurement.Tests.Services
{
    public class PurchaseOrderServiceTests
    {
        private readonly Mock<IPurchaseOrderRepository> _repositoryMock;
        private readonly PurchaseOrderService _service;

        public PurchaseOrderServiceTests()
        {
            _repositoryMock = new Mock<IPurchaseOrderRepository>();
            _service = new PurchaseOrderService(_repositoryMock.Object);
        }

        [Fact]
        public async Task CreateOrderAsync_ValidData_ReturnsCreatedOrder()
        {
            // Arrange
            var supplierName = "ООО Ромашка";
            var items = new List<OrderItem>
            {
                new() { Name = "Молоко", Quantity = 10, UnitPrice = 85.50m },
                new() { Name = "Хлеб", Quantity = 20, UnitPrice = 45.00m }
            };

            var expectedOrder = new PurchaseOrder
            {
                SupplierName = supplierName,
                Items = items,
                Status = OrderStatus.Pending
            };

            _repositoryMock
     .Setup(r => r.AddAsync(It.IsAny<PurchaseOrder>()));
     
            // Act
            var result = await _service.CreateOrderAsync(supplierName, items);

            // Assert
            result.Should().NotBeNull();
            result.SupplierName.Should().Be(supplierName);
            result.Items.Should().HaveCount(2);
            result.Status.Should().Be(OrderStatus.Pending);

            _repositoryMock.Verify(
                r => r.AddAsync(It.IsAny<PurchaseOrder>()),
                Times.Once);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public async Task CreateOrderAsync_EmptySupplierName_ThrowsArgumentException(string? supplierName)
        {
            // Arrange
            var items = new List<OrderItem>
            {
                new() { Name = "Молоко", Quantity = 10, UnitPrice = 85.50m }
            };

            // Act
            Func<Task> act = async () => await _service.CreateOrderAsync(supplierName!, items);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*поставщика*");

            _repositoryMock.Verify(
                r => r.AddAsync(It.IsAny<PurchaseOrder>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateOrderAsync_EmptyItems_ThrowsArgumentException()
        {
            // Arrange
            var items = new List<OrderItem>();

            // Act
            Func<Task> act = async () => await _service.CreateOrderAsync("ООО Ромашка", items);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async Task GetAllOrdersAsync_ReturnsAllOrders()
        {
            // Arrange
            var orders = new List<PurchaseOrder>
            {
                new() { SupplierName = "Поставщик 1" },
                new() { SupplierName = "Поставщик 2" }
            };
            _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(orders);

            // Act
            var result = await _service.GetAllOrdersAsync();

            // Assert
            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetOrderByIdAsync_ExistingId_ReturnsOrder()
        {
            // Arrange
            var id = Guid.NewGuid();
            var order = new PurchaseOrder { Id = id, SupplierName = "ООО Тест" };
            _repositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(order);

            // Act
            var result = await _service.GetOrderByIdAsync(id);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(id);
        }
    }
}
