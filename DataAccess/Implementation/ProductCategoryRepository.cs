using DataAccess.Interfaces;
using DomainModels;

namespace DataAccess.Implementation
{
    public class ProductCategoryRepository : Repository<ProductCategory>, IProductCategoryRepository
    {
        public ProductCategoryRepository(SpxDbContext context) : base(context)
        {
        }
    }
}
