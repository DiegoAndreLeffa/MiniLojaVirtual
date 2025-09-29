// WPFUI/ViewModels/MainViewModel.cs
using Core;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using WPFUI.Commands; // Verifique se este using está aqui

namespace WPFUI.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly IProductRepository _productRepository;
        private readonly ShoppingCart _shoppingCart;

        public ObservableCollection<Product> Products { get; }
        public ObservableCollection<CartItem> CartItems { get; }

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private CartItem? _selectedCartItem;
        public CartItem? SelectedCartItem
        {
            get => _selectedCartItem;
            set
            {
                _selectedCartItem = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private decimal _totalCart;
        public decimal TotalCart
        {
            get => _totalCart;
            set
            {
                _totalCart = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddToCartCommand { get; }
        public ICommand RemoveFromCartCommand { get; }
        public ICommand SimulatePurchaseCommand { get; }

        public MainViewModel(IProductRepository productRepository, ShoppingCart shoppingCart)
        {
            _productRepository = productRepository;
            _shoppingCart = shoppingCart;

            Products = new ObservableCollection<Product>(_productRepository.GetAll());
            CartItems = new ObservableCollection<CartItem>();

            AddToCartCommand = new RelayCommand(AddToCart, CanAddToCart);
            RemoveFromCartCommand = new RelayCommand(RemoveFromCart, CanRemoveFromCart);
            SimulatePurchaseCommand = new RelayCommand(SimulatePurchase, CanSimulatePurchase);

            // Garante que a UI reflita o estado inicial (vazio) do carrinho.
            RefreshCartView();
        }

        private bool CanAddToCart(object? obj) => SelectedProduct != null;

        private void AddToCart(object? obj)
        {
            if (SelectedProduct != null)
            {
                _shoppingCart.AddItem(SelectedProduct, 1);
                RefreshCartView();
            }
        }

        private bool CanRemoveFromCart(object? obj) => SelectedCartItem != null;
        
        private void RemoveFromCart(object? obj)
        {
            if (SelectedCartItem != null)
            {
                _shoppingCart.RemoveItem(SelectedCartItem.ProductId);
                RefreshCartView();
            }
        }

        private bool CanSimulatePurchase(object? obj) => CartItems.Any();

        private void SimulatePurchase(object? obj)
        {
            _shoppingCart.Clear();
            RefreshCartView();
            // Aqui você poderia usar uma biblioteca como o MahApps.Metro ou um serviço para mostrar um diálogo mais elegante.
            // Por simplicidade, o MessageBox do WPF funciona bem.
            // Para usá-lo, adicione "using System.Windows;" no topo do arquivo.
            // MessageBox.Show("Compra simulada com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RefreshCartView()
        {
            CartItems.Clear();
            foreach (var item in _shoppingCart.Items)
            {
                CartItems.Add(item);
            }
            TotalCart = _shoppingCart.GetTotal();
            
            CommandManager.InvalidateRequerySuggested();
        }
    }
}