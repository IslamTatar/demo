using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.IO;
using Avalonia.Media.Imaging;
using demo.Models;
using demo.Services;
using demo.ViewModels;
using System.Linq;

namespace demo;

public partial class AddEditProductWindow : Window
{
    private readonly AddEditProductViewModel _viewModel;
    private byte[]? _selectedImageData;
    private string? _selectedImagePath;
    private bool _isEditMode;

    public AddEditProductWindow(Product? product = null)
    {
        InitializeComponent();
        _isEditMode = product != null;
        _viewModel = new AddEditProductViewModel(product ?? new Product());
        DataContext = _viewModel;
        
        LoadProductData();
    }

    private void LoadProductData()
    {
        var articleBox = this.FindControl<TextBox>("ArticleBox");
        
        if (_isEditMode && _viewModel.Product != null)
        {
            this.Title = "Редактирование товара";
            
            if (articleBox != null)
            {
                articleBox.Text = _viewModel.Product.Article;
                articleBox.IsReadOnly = true;
                articleBox.Background = Avalonia.Media.Brushes.LightGray;
            }
            
            this.FindControl<TextBox>("NameBox")!.Text = _viewModel.Product.Name;
            this.FindControl<TextBox>("PriceBox")!.Text = _viewModel.Product.Price.ToString();
            this.FindControl<TextBox>("UnitBox")!.Text = _viewModel.Product.Unit;
            this.FindControl<TextBox>("StockBox")!.Text = _viewModel.Product.StockQuantity.ToString();
            this.FindControl<TextBox>("DiscountBox")!.Text = _viewModel.Product.Discount.ToString();
            this.FindControl<TextBox>("DescriptionBox")!.Text = _viewModel.Product.Description;
            
            var categoryBox = this.FindControl<ComboBox>("CategoryBox");
            if (categoryBox != null) categoryBox.SelectedItem = _viewModel.Product.Category;
            
            var manufacturerBox = this.FindControl<ComboBox>("ManufacturerBox");
            if (manufacturerBox != null) manufacturerBox.SelectedItem = _viewModel.Product.Manufacturer;
            
            var supplierBox = this.FindControl<ComboBox>("SupplierBox");
            if (supplierBox != null) supplierBox.SelectedItem = _viewModel.Product.Supplier;
            
            if (!string.IsNullOrEmpty(_viewModel.Product.PhotoPath))
            {
                var image = ImageService.LoadImage(_viewModel.Product.PhotoPath);
                if (image != null)
                {
                    this.FindControl<Image>("ProductImage")!.Source = image;
                }
            }
        }
        else
        {
            this.Title = "Добавление товара";
            
            if (articleBox != null)
            {
                articleBox.Text = "";
                articleBox.IsReadOnly = false;
                articleBox.Background = Avalonia.Media.Brushes.White;
            }
        }
    }

    private void BackButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private async void SelectImageButton_Click(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите изображение",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Изображения")
                {
                    Patterns = new[] { "*.jpg", "*.jpeg", "*.png", "*.bmp" }
                }
            }
        });

        if (files.Count > 0)
        {
            var file = files[0];
            var filePath = file.Path.LocalPath;
            
            if (!string.IsNullOrEmpty(filePath))
            {
                try
                {
                    ReleaseProductImage();
                    var image = new Bitmap(filePath);
                    this.FindControl<Image>("ProductImage")!.Source = image;
                    
                    _selectedImageData = File.ReadAllBytes(filePath);
                    _selectedImagePath = filePath;
                }
                catch (Exception ex)
                {
                    var box = MessageBoxManager.GetMessageBoxStandard(
                        "Ошибка", 
                        $"Не удалось загрузить изображение: {ex.Message}", 
                        ButtonEnum.Ok);
                    await box.ShowAsync();
                }
            }
        }
    }

    private async void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            var articleBox = this.FindControl<TextBox>("ArticleBox");
            string article = articleBox?.Text ?? "";
            
            if (string.IsNullOrWhiteSpace(article))
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка", 
                    "Артикул не может быть пустым!", 
                    ButtonEnum.Ok);
                await box.ShowAsync();
                return;
            }
            
            if (!_isEditMode)
            {
                var existingProducts = DatabaseHelper.GetProducts();
                if (existingProducts.Any(p => p.Article == article))
                {
                    var box = MessageBoxManager.GetMessageBoxStandard(
                        "Ошибка", 
                        $"Товар с артикулом '{article}' уже существует!", 
                        ButtonEnum.Ok);
                    await box.ShowAsync();
                    return;
                }
            }
            
            _viewModel.Product.Article = article;
            _viewModel.Product.Name = this.FindControl<TextBox>("NameBox")?.Text ?? "";
            _viewModel.Product.Category = this.FindControl<ComboBox>("CategoryBox")?.SelectedItem as string ?? "";
            _viewModel.Product.Manufacturer = this.FindControl<ComboBox>("ManufacturerBox")?.SelectedItem as string ?? "";
            _viewModel.Product.Supplier = this.FindControl<ComboBox>("SupplierBox")?.SelectedItem as string ?? "";
            
            if (decimal.TryParse(this.FindControl<TextBox>("PriceBox")?.Text, out var price))
                _viewModel.Product.Price = price;
            
            _viewModel.Product.Unit = this.FindControl<TextBox>("UnitBox")?.Text ?? "шт.";
            
            if (int.TryParse(this.FindControl<TextBox>("StockBox")?.Text, out var stock))
                _viewModel.Product.StockQuantity = stock;
            
            if (decimal.TryParse(this.FindControl<TextBox>("DiscountBox")?.Text, out var discount))
                _viewModel.Product.Discount = discount;
            
            _viewModel.Product.Description = this.FindControl<TextBox>("DescriptionBox")?.Text ?? "";
            
            if (_viewModel.Product.Price < 0)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Цена не может быть отрицательной", ButtonEnum.Ok);
                await box.ShowAsync();
                return;
            }
            
            if (_viewModel.Product.StockQuantity < 0)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Количество на складе не может быть отрицательным", ButtonEnum.Ok);
                await box.ShowAsync();
                return;
            }
            
            if (_viewModel.Product.Discount < 0 || _viewModel.Product.Discount > 100)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Скидка должна быть в диапазоне 0-100%", ButtonEnum.Ok);
                await box.ShowAsync();
                return;
            }
            
            if (_selectedImageData != null)
            {
                var oldPhotoPath = _isEditMode ? _viewModel.Product.PhotoPath : null;

                using var stream = new MemoryStream(_selectedImageData);
                var fileName = ImageService.SaveImage(stream, Path.GetFileName(_selectedImagePath ?? "image.jpg"));
                if (string.IsNullOrEmpty(fileName))
                {
                    var box = MessageBoxManager.GetMessageBoxStandard(
                        "Ошибка",
                        "Не удалось сохранить изображение.",
                        ButtonEnum.Ok);
                    await box.ShowAsync();
                    return;
                }

                _viewModel.Product.PhotoPath = fileName;

                ReleaseProductImage();

                if (!string.IsNullOrEmpty(oldPhotoPath) &&
                    !string.Equals(Path.GetFileName(oldPhotoPath), fileName, StringComparison.OrdinalIgnoreCase))
                {
                    ImageService.DeleteImage(oldPhotoPath);
                }
            }
            
            if (_isEditMode)
            {
                DatabaseHelper.UpdateProduct(_viewModel.Product);
            }
            else
            {
                DatabaseHelper.AddProduct(_viewModel.Product);
            }
            
            await MessageBoxManager.GetMessageBoxStandard("Успех", "Товар успешно сохранён!", ButtonEnum.Ok).ShowAsync();
            Close();
        }
        catch (Exception ex)
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                "Ошибка", 
                $"Ошибка при сохранении: {ex.Message}", 
                ButtonEnum.Ok);
            await box.ShowAsync();
        }
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ReleaseProductImage()
    {
        var productImage = this.FindControl<Image>("ProductImage");
        if (productImage?.Source is IDisposable disposable)
        {
            productImage.Source = null;
            disposable.Dispose();
        }
        else if (productImage != null)
        {
            productImage.Source = null;
        }
    }
}