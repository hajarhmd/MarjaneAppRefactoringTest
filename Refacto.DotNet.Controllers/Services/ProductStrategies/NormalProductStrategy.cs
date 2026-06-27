using Refacto.DotNet.Controllers.Entities;
using Refacto.DotNet.Controllers.Services.Impl;

namespace Refacto.DotNet.Controllers.Services.ProductStrategies
{
    public class NormalProductStrategy : IProductStrategy

    {
        private readonly ProductService _ps;
        public string ProductType => "NORMAL";

        public NormalProductStrategy(ProductService ps) => _ps = ps;

        public void ProcessProduct(Product p, DateTime today)
        {
            if (p.Available > 0)
            {
                p.Available--;
            }
            else if (p.LeadTime > 0)
            {
                _ps.NotifyDelay(p.LeadTime, p);
            }
        }
    }
}
