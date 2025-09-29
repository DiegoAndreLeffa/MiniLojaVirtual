using Core;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure
{
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Notebook Gamer", Price = 7500.00m, Description = "Notebook de alta performance para jogos." },
            new Product { Id = 2, Name = "Mouse Sem Fio", Price = 150.00m, Description = "Mouse ergonômico com conexão Bluetooth." },
            new Product { Id = 3, Name = "Teclado Mecânico", Price = 450.00m, Description = "Teclado com switches mecânicos para melhor feedback." }
        };

        public IEnumerable<Product> GetAll()
        {
            return _products;
        }

        public Product? GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
    }
}