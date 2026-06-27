using Refacto.DotNet.Controllers.Entities;
using Refacto.DotNet.Controllers.Services.Impl;

namespace Refacto.DotNet.Controllers.Services.ProductStrategies
{
    public class SeasonalProductStrategy : IProductStrategy
    {
        private readonly ProductService _ps;
        public string ProductType => "SEASONAL";

        public SeasonalProductStrategy(ProductService ps) => _ps = ps;

        public void ProcessProduct(Product p, DateTime today)
        {
            if (today > p.SeasonStartDate && today < p.SeasonEndDate && p.Available > 0)
            {
                p.Available--;
            }
            else
            {
                _ps.HandleSeasonalProduct(p);
            }
        }
    }
}
