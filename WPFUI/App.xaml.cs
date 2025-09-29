using System.Windows;
using Core;
using Infrastructure;

namespace WPFUI
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            IProductRepository productRepository = new InMemoryProductRepository();
            ShoppingCart shoppingCart = new ShoppingCart();

            var mainViewModel = new ViewModels.MainViewModel(productRepository, shoppingCart);

            var mainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };

            mainWindow.Show();

            base.OnStartup(e);
        }
    }
}