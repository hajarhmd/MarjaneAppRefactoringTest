using Refacto.DotNet.Controllers.Services.Impl;
using Refacto.DotNet.Controllers.Services.ProductStrategies;

namespace Refacto.DotNet.Controllers.Services.ProductFactories
{
    public class ProductStrategyFactory : IProductStrategyFactory

    {
        //private readonly ProductService _ps;
        private readonly Dictionary<string, IProductStrategy> _strategies;
        public ProductStrategyFactory(IEnumerable<IProductStrategy> strategies)
        {
            _strategies = strategies.ToDictionary(s => s.ProductType.ToUpperInvariant());
        }

        public IProductStrategy? GetStrategy(string productType)
        {
            

        _strategies.TryGetValue(productType.ToUpperInvariant(), out var strategy);
            return strategy;
            }
        }
    }
