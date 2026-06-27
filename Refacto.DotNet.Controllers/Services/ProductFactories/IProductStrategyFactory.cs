using Refacto.DotNet.Controllers.Services.ProductStrategies;

namespace Refacto.DotNet.Controllers.Services.ProductFactories
{
    public interface IProductStrategyFactory
    {
        IProductStrategy? GetStrategy(string productType);
    }
}
