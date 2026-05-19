using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;
using Avalonia.Media;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System.Collections.ObjectModel;
using demo.Models;
using demo.Services;
using demo.ViewModels;
using Avalonia;

namespace demo;

public partial class OrdersWindow : Window
{
    private readonly User _currentUser;
    public ObservableCollection<OrderViewModel> Orders { get; } = new();
    public bool IsAdmin { get; }
    private Border? _selectedBorder = null;
    private OrderViewModel? _selectedOrder = null;

    public OrdersWindow(User user)
    {
        InitializeComponent();
        _currentUser = user;
        IsAdmin = user.Role == "Администратор";
        DataContext = this;
        
        LoadOrders();
        SetupButtonsVisibility();
    }

    private void SetupButtonsVisibility()
    {
        var addButton = this.FindControl<Button>("AddOrderButton");
        var editButton = this.FindControl<Button>("EditOrderButton");
        var deleteButton = this.FindControl<Button>("DeleteOrderButton");
        
        if (addButton != null) addButton.IsVisible = IsAdmin;
        if (editButton != null) editButton.IsVisible = IsAdmin;
        if (deleteButton != null) deleteButton.IsVisible = IsAdmin;
    }

    private void LoadOrders()
    {
        Orders.Clear();
        var orders = DatabaseHelper.GetOrders();
        
        foreach (var order in orders)
        {
            Orders.Add(new OrderViewModel(order));
        }
        
        var itemsControl = this.FindControl<ItemsControl>("OrdersItemsControl");
        if (itemsControl != null) itemsControl.ItemsSource = Orders;
        
        ClearSelection();
    }

    private void OnOrderSelected(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.DataContext is OrderViewModel selected)
        {
            ClearSelection();
            
            _selectedBorder = border;
            _selectedBorder.BorderBrush = new SolidColorBrush(Color.Parse("#4B0082"));
            _selectedBorder.BorderThickness = new Thickness(3);
            
            _selectedOrder = selected;
        }
    }

    private void ClearSelection()
    {
        if (_selectedBorder != null)
        {
            _selectedBorder.BorderBrush = new SolidColorBrush(Color.Parse("#6A5ACD"));
            _selectedBorder.BorderThickness = new Thickness(1);
            _selectedBorder = null;
        }
        _selectedOrder = null;
    }

    // Кнопка Назад
    private void BackButton_Click(object? sender, RoutedEventArgs e)
    {
        var mainWindow = new MainWindow(_currentUser);
        mainWindow.Show();
        Close();
    }

    private async void AddOrderButton_Click(object? sender, RoutedEventArgs e)
    {
        if (!IsAdmin) return;
        
        var window = new AddEditOrderWindow();
        await window.ShowDialog(this);
        LoadOrders();
    }

    private async void EditOrderButton_Click(object? sender, RoutedEventArgs e)
    {
        if (!IsAdmin) return;
        
        if (_selectedOrder != null)
        {
            var window = new AddEditOrderWindow(_selectedOrder.Order);
            await window.ShowDialog(this);
            LoadOrders();
            ClearSelection();
        }
        else
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                "Внимание", 
                "Выберите заказ для редактирования (нажмите на карточку заказа)", 
                ButtonEnum.Ok);
            await box.ShowAsync();
        }
    }

    private async void DeleteOrderButton_Click(object? sender, RoutedEventArgs e)
    {
        if (!IsAdmin) return;
        
        if (_selectedOrder != null)
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                "Подтверждение",
                $"Удалить заказ №{_selectedOrder.OrderNumber}?",
                ButtonEnum.YesNo);
            var result = await box.ShowAsync();
            
            if (result == ButtonResult.Yes)
            {
                DatabaseHelper.DeleteOrder(_selectedOrder.Id);
                LoadOrders();
                ClearSelection();
                
                var successBox = MessageBoxManager.GetMessageBoxStandard(
                    "Успех", 
                    "Заказ успешно удалён", 
                    ButtonEnum.Ok);
                await successBox.ShowAsync();
            }
        }
        else
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                "Внимание", 
                "Выберите заказ для удаления (нажмите на карточку заказа)", 
                ButtonEnum.Ok);
            await box.ShowAsync();
        }
    }
}