using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using Refacto.DotNet.Controllers.Database.Context;
using Refacto.DotNet.Controllers.Entities;
using Refacto.DotNet.Controllers.Services;
using Refacto.DotNet.Controllers.Services.Impl;
using Refacto.DotNet.Controllers.Services.ProductStrategies;

namespace Refacto.DotNet.Controllers.Tests.Services
{
    public class MyUnitTests
    {
        private readonly Mock<INotificationService> _mockNotificationService;
        private readonly Mock<AppDbContext> _mockDbContext;
        private readonly Mock<DbSet<Product>> _mockDbSet;
        private readonly ProductService _productService;
        private readonly DateTime _today;

        public MyUnitTests()
        {
            _mockNotificationService = new Mock<INotificationService>();
            _mockDbContext = new Mock<AppDbContext>();
            _mockDbSet = new Mock<DbSet<Product>>();
            _ = _mockDbContext.Setup(x => x.Products).ReturnsDbSet(Array.Empty<Product>());
            _productService = new ProductService(_mockNotificationService.Object, _mockDbContext.Object);
            _today = new DateTime(2026, 6, 27); ;
        }

        [Fact]
        public void Test()
        {
            // GIVEN
            Product product = new()
            {
                LeadTime = 15,
                Available = 0,
                Type = "NORMAL",
                Name = "RJ45 Cable"
            };

            // WHEN
            _productService.NotifyDelay(product.LeadTime, product);

            // THEN
            Assert.Equal(0, product.Available);
            Assert.Equal(15, product.LeadTime);
            _mockDbContext.Verify(ctx => ctx.SaveChanges(), Times.Once());
            _mockNotificationService.Verify(service => service.SendDelayNotification(product.LeadTime, product.Name), Times.Once());
        }


        [Fact]
        public void NormalProduct_WithAvailableStock_DecrementsStockByOne()
        {
            // Arrange
            var strategy = new NormalProductStrategy(_productService);
            var product = new Product { Type = "NORMAL", Available = 10, LeadTime = 20 };

            // Act
            strategy.ProcessProduct(product, _today);

            // Assert
            Assert.Equal(4, product.Available);
            _mockNotificationService.Verify(s => s.SendDelayNotification(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void NormalProduct_WithNoStockAndValidLeadTime_TriggersNotifyDelay()
        {
            // Arrange
            var strategy = new NormalProductStrategy(_productService);
            var product = new Product { Type = "NORMAL", Available = 0, LeadTime = 10 };

            // Act
            strategy.ProcessProduct(product, _today);

            // Assert
            Assert.Equal(0, product.Available);
            _mockNotificationService.Verify(service => service.SendDelayNotification(product.LeadTime, product.Name), Times.Once());
        }

        // the same Logic for other types of products 
        // if we had time we can also mock product service by Adding IProductService interface

    }
}
