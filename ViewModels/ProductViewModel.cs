using System;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using demo.Models;
using demo.ViewModels;

namespace demo.ViewModels
{
    public class ProductViewModel : ViewModelBase
    {
        public Product Product { get; }
        private Bitmap? _productImage;
        private readonly string _userRole;

        public Bitmap? ProductImage
        {
            get => _productImage;
            set => Set(ref _productImage, value);
        }

        public int Id => Product.Id;
        public string Article => Product.Article;
        public string Name => Product.Name;
        public string Category => Product.Category;
        public string Description => Product.Description;
        public string Manufacturer => Product.Manufacturer;
        public string Supplier => Product.Supplier;
        public decimal Price => Product.Price;
        public string Unit => Product.Unit;
        public int StockQuantity => Product.StockQuantity;
        public decimal Discount => Product.Discount;
        public decimal FinalPrice => Product.FinalPrice;

        public string OriginalPriceText => $"{Price:N0} ₽";
        public string FinalPriceText => $"{FinalPrice:N0} ₽";
        public string DiscountText => Discount > 0 ? $"Скидка: {Discount:F1}%" : "";
        public string StockText => StockQuantity > 0 ? $"В наличии: {StockQuantity} {Unit}" : "Нет в наличии";
        
        // Для видимости текста скидки
        public bool IsDiscountActive => Discount > 0;
        public bool IsDiscountNotActive => Discount == 0;
        


        // Подсветка цен (скидка > 0)
        public TextDecorationCollection? PriceDecoration => Discount > 0 ? TextDecorations.Strikethrough : null;
        public IBrush PriceColor => Discount > 0 ? Brushes.Red : Brushes.Black;
        public IBrush FinalPriceColor => Brushes.Black;

        // Подсветка фона товара
        public IBrush BackgroundColor
        {
            get
            {
                // Если товара нет на складе - серый фон
                if (StockQuantity <= 0)
                    return new SolidColorBrush(Color.Parse("#D3D3D3"));
                
                // Если скидка больше 15% - фон #483D8B
                if (Discount > 15)
                    return new SolidColorBrush(Color.Parse("#483D8B"));
                
                // Обычный фон
                return new SolidColorBrush(Colors.White);
            }
        }

        public IBrush StockColor => StockQuantity > 0 ? Brushes.Green : Brushes.Gray;

        // Кнопка заказа видна только авторизованному клиенту
        public bool IsClient => _userRole == "Авторизированный клиент";

        public ProductViewModel(Product product, string userRole)
        {
            Product = product;
            _userRole = userRole;
        }
    }
}