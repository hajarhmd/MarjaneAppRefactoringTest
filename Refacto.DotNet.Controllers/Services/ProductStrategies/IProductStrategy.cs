using Refacto.DotNet.Controllers.Entities;

namespace Refacto.DotNet.Controllers.Services.ProductStrategies
{
    public interface IProductStrategy
    {
        string ProductType { get; }
        void ProcessProduct(Product product, DateTime today);
    }
}
