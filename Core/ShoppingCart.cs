using System.Collections.Generic;
using System.Linq;

namespace Core
{
    public class ShoppingCart
    {
        private readonly List<CartItem> _items = new List<CartItem>();

        public IEnumerable<CartItem> Items => _items.AsReadOnly();

        public void AddItem(Product product, int quantity)
        {
            if (product == null || quantity <= 0) return;

            var existingItem = _items.FirstOrDefault(i => i.ProductId == product.Id);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                _items.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = quantity
                });
            }
        }

        public void RemoveItem(int productId)
        {
            var itemToRemove = _items.FirstOrDefault(i => i.ProductId == productId);
            if (itemToRemove != null)
            {
                _items.Remove(itemToRemove);
            }
        }

        public decimal GetTotal()
        {
            return _items.Sum(item => item.TotalPrice);
        }

        public void Clear()
        {
            _items.Clear();
        }
    }
}