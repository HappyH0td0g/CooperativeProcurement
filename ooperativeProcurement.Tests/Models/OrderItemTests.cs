using CoopertaiveProcurement.Core.Models;
using CoopertaiveProcurement.Core.Models;
using FluentAssertions;
using Xunit;

namespace CooperativeProcurement.Tests.Models
{
    public class OrderItemTests
    {
        [Fact]
        public void TotalPrice_ValidQuantityAndPrice_ReturnsProduct()
        {
            // Arrange
            var item = new OrderItem
            {
                Name = "Молоко",
                Quantity = 10,
                UnitPrice = 85.50m
            };

            // Act
            var total = item.TotalPrice;

            // Assert
            total.Should().Be(855.00m);
        }

        [Fact]
        public void TotalPrice_ZeroQuantity_ReturnsZero()
        {
            // Arrange
            var item = new OrderItem
            {
                Name = "Хлеб",
                Quantity = 0,
                UnitPrice = 45.00m
            };

            // Act
            var total = item.TotalPrice;

            // Assert
            total.Should().Be(0m);
        }
    }
}
