using System.Collections.Generic;

namespace Core
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product? GetById(int id);
    }
}