using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Refacto.DotNet.Controllers.Database.Context;
using Refacto.DotNet.Controllers.Dtos.Product;
using Refacto.DotNet.Controllers.Services.Impl;
using Refacto.DotNet.Controllers.Services.ProductFactories;
using System.Runtime.CompilerServices;

namespace Refacto.DotNet.Controllers.Controllers
{
    [ApiController]
    [Route("orders")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        private readonly ProductStrategyFactory _productStrategyFactory;

        public OrdersController(AppDbContext ctx, ProductStrategyFactory productStrategyFactory)
        {
            
            _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
            _productStrategyFactory = productStrategyFactory ?? throw new ArgumentNullException(nameof(productStrategyFactory));
        }

        [HttpPost("{orderId}/processOrder")]
        [ProducesResponseType(200)]
        public async Task<ActionResult<ProcessOrderResponse>> ProcessOrderAsync(long orderId)
        {
        
            var order = await _ctx.Orders
                .Include(o => o.Items)
                .SingleOrDefaultAsync(o => o.Id == orderId);

            if (order?.Items == null)
            {
                return NotFound($"Order with ID {orderId} not found.");
            }

            foreach (var product in order.Items)
            {
                var today = DateTime.Today;
                var productStrategy = _productStrategyFactory.GetStrategy(product.Type);
                productStrategy?.ProcessProduct(product, today);
            }
            await _ctx.SaveChangesAsync();
            return new ProcessOrderResponse(order.Id);
        }
    }
}
