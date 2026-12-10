using CoopertaiveProcurement.Core.Models;
using CoopertaiveProcurement.Core.Models;
using FluentAssertions;
using Xunit;

namespace CooperativeProcurement.Tests.Models
{
    public class PurchaseOrderTests
    {
        [Fact]
        public void TotalAmount_MultipleItems_ReturnsCorrectSum()
        {
            // Arrange
            var order = new PurchaseOrder
            {
                Items = new List<OrderItem>
                {
                    new() { Name = "Молоко", Quantity = 10, UnitPrice = 85.50m }, // 855.00
                    new() { Name = "Хлеб", Quantity = 20, UnitPrice = 45.00m },   // 900.00
                    new() { Name = "Сыр", Quantity = 5, UnitPrice = 350.00m }     // 1750.00
                }
            };

            // Act
            var total = order.TotalAmount;

            // Assert
            total.Should().Be(3505.00m);
        }

        [Fact]
        public void TotalAmount_EmptyItems_ReturnsZero()
        {
            // Arrange
            var order = new PurchaseOrder
            {
                Items = new List<OrderItem>()
            };

            // Act
            var total = order.TotalAmount;

            // Assert
            total.Should().Be(0m);
        }

        [Fact]
        public void IsValid_ValidOrder_ReturnsTrue()
        {
            // Arrange
            var order = new PurchaseOrder
            {
                SupplierName = "ООО Ромашка",
                Items = new List<OrderItem>
                {
                    new() { Name = "Молоко", Quantity = 10, UnitPrice = 85.50m }
                }
            };

            // Act
            var isValid = order.IsValid();

            // Assert
            isValid.Should().BeTrue();
        }

        [Fact]
        public void IsValid_EmptySupplierName_ReturnsFalse()
        {
            // Arrange
            var order = new PurchaseOrder
            {
                SupplierName = "",
                Items = new List<OrderItem>
                {
                    new() { Name = "Молоко", Quantity = 10, UnitPrice = 85.50m }
                }
            };

            // Act
            var isValid = order.IsValid();

            // Assert
            isValid.Should().BeFalse();
        }

        [Fact]
        public void IsValid_EmptyItems_ReturnsFalse()
        {
            // Arrange
            var order = new PurchaseOrder
            {
                SupplierName = "ООО Ромашка",
                Items = new List<OrderItem>()
            };

            // Act
            var isValid = order.IsValid();

            // Assert
            isValid.Should().BeFalse();
        }

        [Fact]
        public void IsValid_NegativeQuantity_ReturnsFalse()
        {
            // Arrange
            var order = new PurchaseOrder
            {
                SupplierName = "ООО Ромашка",
                Items = new List<OrderItem>
                {
                    new() { Name = "Молоко", Quantity = -5, UnitPrice = 85.50m }
                }
            };

            // Act
            var isValid = order.IsValid();

            // Assert
            isValid.Should().BeFalse();
        }
    }
}
