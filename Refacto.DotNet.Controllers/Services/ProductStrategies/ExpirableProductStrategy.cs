using Refacto.DotNet.Controllers.Entities;
using Refacto.DotNet.Controllers.Services.Impl;

namespace Refacto.DotNet.Controllers.Services.ProductStrategies
{
    public class ExpirableProductStrategy : IProductStrategy
    {
        private readonly ProductService _ps;
        public string ProductType => "EXPIRABLE";

        public ExpirableProductStrategy(ProductService ps) => _ps = ps;

        public void ProcessProduct(Product p, DateTime today)
        {
            if (p.Available > 0 && p.ExpiryDate > today)
            {
                p.Available--;
            }
            else
            {
                _ps.HandleExpiredProduct(p);
            }
        }
}
