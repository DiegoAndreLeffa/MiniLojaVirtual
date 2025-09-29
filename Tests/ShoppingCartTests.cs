using Core;
using Xunit;

namespace Tests
{
    public class ShoppingCartTests
    {
        [Fact]
        public void AddItem_Should_AddNewItem_When_ProductIsNew()
        {
            var cart = new ShoppingCart();
            var product = new Product { Id = 1, Name = "Test Product", Price = 10.00m };

            cart.AddItem(product, 1);

            var cartItem = Assert.Single(cart.Items);
            Assert.Equal(1, cartItem.ProductId);
            Assert.Equal(1, cartItem.Quantity);
            Assert.Equal(10.00m, cart.GetTotal());
        }

        [Fact]
        public void AddItem_Should_IncreaseQuantity_When_ProductExists()
        {

            var cart = new ShoppingCart();
            var product = new Product { Id = 1, Name = "Test Product", Price = 10.00m };
            cart.AddItem(product, 1);

            cart.AddItem(product, 2);

            var cartItem = Assert.Single(cart.Items);
            Assert.Equal(3, cartItem.Quantity);
            Assert.Equal(30.00m, cart.GetTotal());
        }

        [Fact]
        public void RemoveItem_Should_RemoveProductFromCart()
        {

            var cart = new ShoppingCart();
            var product = new Product { Id = 1, Name = "Test Product", Price = 10.00m };
            cart.AddItem(product, 1);

            cart.RemoveItem(product.Id);

            Assert.Empty(cart.Items);
            Assert.Equal(0, cart.GetTotal());
        }
    }
}