using Moq;
using Refacto.DotNet.Controllers.Services.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refacto.Dotnet.Controllers.Tests.Services
{
    internal class ProductStrategyTest
    {

        private readonly Mock<ProductService> _mockProductService;
        private readonly DateTime _today;

        public ProductStrategyTest()
        {
            _mockProductService = new Mock<ProductService>();
            _today = new DateTime(2026, 6, 27);
        }
    }
}
