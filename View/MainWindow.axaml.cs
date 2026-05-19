using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using demo.Models;
using demo.Services;
using demo.ViewModels;
using Avalonia;

namespace demo;

public partial class MainWindow : Window
{
    private readonly User _currentUser;
    private readonly MainViewModel _viewModel;
    private readonly string _assetsPath;
    private static bool _isEditWindowOpen = false;
    private Border? _selectedBorder = null;

    public MainWindow(User user)
    {
        InitializeComponent();
        _currentUser = user;
        _viewModel = new MainViewModel(user);
        DataContext = _viewModel;
        
        _assetsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
        
        if (!Directory.Exists(_assetsPath))
        {
            Directory.CreateDirectory(_assetsPath);
        }
        
        LoadCategories();
        LoadProducts();
        SetupUIBasedOnRole();
        
        _viewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(MainViewModel.SearchText))
            {
                ApplyFilterAndSearch();
            }
        };
    }

    private void LoadCategories()
    {
        var categories = DatabaseHelper.GetCategories();
        
        // Категории в ComboBox
        var categoryComboBox = this.FindControl<ComboBox>("CategoryFilterBox");
        if (categoryComboBox != null)
        {
            categoryComboBox.Items.Clear();
            categoryComboBox.Items.Add("Все");
            foreach (var cat in categories)
            {
                categoryComboBox.Items.Add(cat);
            }
            categoryComboBox.SelectedIndex = 0;
        }
        
        _viewModel.Categories.Clear();
        _viewModel.Categories.Add("Все");
        foreach (var cat in categories)
        {
            _viewModel.Categories.Add(cat);
        }
        
    }

    private void SetupUIBasedOnRole()
    {
        bool isManagerOrAdmin = _currentUser.Role == "Менеджер" || _currentUser.Role == "Администратор";
        
        var searchBorder = this.FindControl<Border>("SearchBorder");
        var filterBorder = this.FindControl<Border>("FilterBorder");
        
        if (searchBorder != null) searchBorder.IsVisible = isManagerOrAdmin;
        if (filterBorder != null) filterBorder.IsVisible = isManagerOrAdmin;
        
        var adminButtonsBorder = this.FindControl<Border>("AdminButtonsBorder");
        if (adminButtonsBorder != null) 
            adminButtonsBorder.IsVisible = _currentUser.Role == "Администратор";
        
        var managerOrdersBorder = this.FindControl<Border>("ManagerOrdersBorder");
        if (managerOrdersBorder != null) 
            managerOrdersBorder.IsVisible = _currentUser.Role == "Менеджер";
    }

    private void LoadProducts()
    {
        var products = DatabaseHelper.GetProducts();
        UpdateProductsList(products);
        ClearSelection();
    }

    private void UpdateProductsList(List<Product> products)
    {
        _viewModel.Products.Clear();
        
        // Путь к папке Assets
        string assetsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
        
        if (Directory.Exists(assetsPath))
        {
            var files = Directory.GetFiles(assetsPath);
        }
        
        foreach (var product in products)
        {
            var vm = new ProductViewModel(product, _currentUser.Role);
            
            // Загрузка изображения
            if (!string.IsNullOrEmpty(product.PhotoPath))
            {
                try
                {
                    string fullPath = Path.Combine(assetsPath, product.PhotoPath);
                    
                    if (!File.Exists(fullPath))
                    {
                        string nameWithoutExt = Path.GetFileNameWithoutExtension(product.PhotoPath);
                        string[] extensions = { ".jpg", ".jpeg", ".png", ".JPG", ".JPEG", ".PNG" };
                        
                        foreach (var ext in extensions)
                        {
                            string testPath = Path.Combine(assetsPath, nameWithoutExt + ext);
                            if (File.Exists(testPath))
                            {
                                fullPath = testPath;
                                break;
                            }
                        }
                    }
                    
                    if (File.Exists(fullPath))
                    {
                        using var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
                        vm.ProductImage = new Bitmap(fileStream);
                    }
                    else
                    {
                        // Картинка-заглушка
                        string picturePath = Path.Combine(assetsPath, "picture.png");
                        if (File.Exists(picturePath))
                        {
                            using var fileStream = new FileStream(picturePath, FileMode.Open, FileAccess.Read);
                            vm.ProductImage = new Bitmap(fileStream);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка загрузки фото для товара {product.Article}: {ex.Message}");
                }
            }
            else
            {
                try
                {
                    string picturePath = Path.Combine(assetsPath, "picture.png");
                    if (File.Exists(picturePath))
                    {
                        using var fileStream = new FileStream(picturePath, FileMode.Open, FileAccess.Read);
                        vm.ProductImage = new Bitmap(fileStream);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка загрузки заглушки: {ex.Message}");
                }
            }
            
            _viewModel.Products.Add(vm);
        }
    }

    private void ApplyFilterAndSearch()
    {
        string? selectedCategory = _viewModel.SelectedCategory == "Все" ? null : _viewModel.SelectedCategory;
        
        var filtered = DatabaseHelper.GetProductsWithFilter(
            _viewModel.SearchText,
            selectedCategory,
            _viewModel.SelectedSort == "По умолчанию" ? null : _viewModel.SelectedSort,
            _viewModel.SelectedDiscountRange);
        
        UpdateProductsList(filtered);
    }

    // Обработчик выбора категории
    private void CategoryFilterBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var comboBox = sender as ComboBox;
        if (comboBox?.SelectedItem is string selectedCategory)
        {
            _viewModel.SelectedCategory = selectedCategory;
            ApplyFilterAndSearch();
        }
    }

    private void Filter_Changed(object? sender, SelectionChangedEventArgs e)
    {
        ApplyFilterAndSearch();
    }

    private void SearchTextBox_KeyUp(object? sender, KeyEventArgs e)
    {
        ApplyFilterAndSearch();
    }

    private void OnProductSelected(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.DataContext is ProductViewModel vm)
        {
            ClearSelection();
            
            _selectedBorder = border;
            _selectedBorder.BorderBrush = new SolidColorBrush(Color.Parse("#4B0082"));
            _selectedBorder.BorderThickness = new Thickness(3);
            
            _viewModel.SelectedProduct = vm;
        }
    }

    private void ClearSelection()
    {
        if (_selectedBorder != null)
        {
            _selectedBorder.BorderBrush = new SolidColorBrush(Color.Parse("LightGray"));
            _selectedBorder.BorderThickness = new Thickness(1);
            _selectedBorder = null;
        }
        _viewModel.SelectedProduct = null;
    }

    private async void AddProductButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_currentUser.Role != "Администратор") return;
        
        if (_isEditWindowOpen)
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                "Внимание", 
                "Окно добавления/редактирования уже открыто", 
                ButtonEnum.Ok);
            await box.ShowAsync();
            return;
        }
        
        _isEditWindowOpen = true;
        var addWindow = new AddEditProductWindow();
        await addWindow.ShowDialog(this);
        _isEditWindowOpen = false;
        LoadProducts();
    }

    private async void EditProductButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_currentUser.Role != "Администратор") return;
        
        var selected = _viewModel.SelectedProduct;
        
        if (selected == null)
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                "Внимание", 
                "Выберите товар для редактирования (нажмите на карточку товара)", 
                ButtonEnum.Ok);
            await box.ShowAsync();
            return;
        }
        
        if (_isEditWindowOpen)
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                "Внимание", 
                "Окно добавления/редактирования уже открыто", 
                ButtonEnum.Ok);
            await box.ShowAsync();
            return;
        }
        
        _isEditWindowOpen = true;
        var editWindow = new AddEditProductWindow(selected.Product);
        await editWindow.ShowDialog(this);
        _isEditWindowOpen = false;
        LoadProducts();
        ClearSelection();
    }

    private async void DeleteProductButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_currentUser.Role != "Администратор") return;
        
        var selected = _viewModel.SelectedProduct;
        
        if (selected == null)
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                "Внимание", 
                "Выберите товар для удаления (нажмите на карточку товара)", 
                ButtonEnum.Ok);
            await box.ShowAsync();
            return;
        }
        
        if (DatabaseHelper.IsProductInOrders(selected.Id))
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                "Ошибка", 
                "Нельзя удалить товар, который присутствует в заказах", 
                ButtonEnum.Ok);
            await box.ShowAsync();
            return;
        }
        
        var confirmBox = MessageBoxManager.GetMessageBoxStandard(
            "Подтверждение",
            $"Удалить товар '{selected.Name}'?",
            ButtonEnum.YesNo);
        var result = await confirmBox.ShowAsync();
        
        if (result == ButtonResult.Yes)
        {
            try
            {
                if (!string.IsNullOrEmpty(selected.Product.PhotoPath))
                {
                    string fullPath = Path.Combine(_assetsPath, selected.Product.PhotoPath);
                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                    }
                    ImageService.DeleteImage(selected.Product.PhotoPath);
                }
                
                DatabaseHelper.DeleteProduct(selected.Id);
                LoadProducts();
                ClearSelection();
                
                var successBox = MessageBoxManager.GetMessageBoxStandard(
                    "Успех", 
                    "Товар успешно удалён", 
                    ButtonEnum.Ok);
                await successBox.ShowAsync();
            }
            catch (Exception ex)
            {
                var errorBox = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка", 
                    ex.Message, 
                    ButtonEnum.Ok);
                await errorBox.ShowAsync();
            }
        }
    }

    private void OrdersButton_Click(object? sender, RoutedEventArgs e)
    {
        var ordersWindow = new OrdersWindow(_currentUser);
        ordersWindow.ShowDialog(this);
    }

    private async void OrderButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_currentUser.Role != "Авторизированный клиент")
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                "Доступ запрещен",
                "Только авторизованные клиенты могут оформлять заказы",
                ButtonEnum.Ok);
            await box.ShowAsync();
            return;
        }
        
        var button = sender as Button;
        var product = button?.Tag as Product;
        
        if (product != null)
        {
            var orderWindow = new AddEditOrderWindow(product, _currentUser);
            await orderWindow.ShowDialog(this);
        }
    }

    private void LogoutButton_Click(object? sender, RoutedEventArgs e)
    {
        var loginWindow = new LoginWindow();
        loginWindow.Show();
        Close();
    }
}