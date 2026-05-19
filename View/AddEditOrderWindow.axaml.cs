using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Linq;
using demo.Models;
using demo.Services;
using demo.ViewModels;

namespace demo;

public partial class AddEditOrderWindow : Window
{
    private readonly AddEditOrderViewModel _viewModel;

    public AddEditOrderWindow(Order? order = null)
    {
        InitializeComponent();
        _viewModel = new AddEditOrderViewModel(order ?? new Order());
        DataContext = _viewModel;
        
        LoadOrderData();
    }

    // Конструктор для оформления заказа
    public AddEditOrderWindow(Product product, User user)
    {
        InitializeComponent();
        
        var order = new Order
        {
            OrderDetails = $"{product.Article}, 1",
            UserFullName = user.FullName,
            OrderDate = DateTime.Today,
            Status = "Новый",
            PickupCode = new Random().Next(100, 999).ToString()
        };
        
        _viewModel = new AddEditOrderViewModel(order);
        DataContext = _viewModel;
        
        this.FindControl<TextBox>("OrderDetailsBox")!.IsReadOnly = true;
        this.FindControl<TextBox>("UserFullNameBox")!.IsReadOnly = true;
        
        LoadOrderData();
    }

    private void LoadOrderData()
    {
        if (_viewModel.IsEditMode && _viewModel.Order != null)
        {
            this.FindControl<TextBox>("OrderNumberBox")!.Text = _viewModel.Order.OrderNumber.ToString();
            this.FindControl<TextBox>("OrderDetailsBox")!.Text = _viewModel.Order.OrderDetails;
            this.FindControl<DatePicker>("OrderDatePicker")!.SelectedDate = _viewModel.Order.OrderDate;
            this.FindControl<TextBox>("UserFullNameBox")!.Text = _viewModel.Order.UserFullName;
            this.FindControl<TextBox>("PickupCodeBox")!.Text = _viewModel.Order.PickupCode;
            this.FindControl<ComboBox>("StatusBox")!.SelectedItem = _viewModel.Order.Status;
            
            if (_viewModel.Order.PickupPointId.HasValue)
            {
                var pickupPoint = _viewModel.PickupPoints.FirstOrDefault(pp => pp.Id == _viewModel.Order.PickupPointId);
                this.FindControl<ComboBox>("PickupPointBox")!.SelectedItem = pickupPoint;
            }
        }
        else
        {
            this.FindControl<DatePicker>("OrderDatePicker")!.SelectedDate = DateTime.Today;
            this.FindControl<ComboBox>("StatusBox")!.SelectedItem = "Новый";
        }
    }

    private void BackButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private async void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (_viewModel.IsEditMode)
            {
                _viewModel.Order.OrderNumber = int.TryParse(this.FindControl<TextBox>("OrderNumberBox")?.Text, out var num) ? num : 0;
            }
            
            _viewModel.Order.OrderDetails = this.FindControl<TextBox>("OrderDetailsBox")?.Text ?? "";
            
            var selectedDate = this.FindControl<DatePicker>("OrderDatePicker")?.SelectedDate;
            _viewModel.Order.OrderDate = selectedDate?.DateTime ?? DateTime.Today;
            
            _viewModel.Order.UserFullName = this.FindControl<TextBox>("UserFullNameBox")?.Text ?? "";
            _viewModel.Order.PickupCode = this.FindControl<TextBox>("PickupCodeBox")?.Text ?? "";
            
            var statusBox = this.FindControl<ComboBox>("StatusBox");
            _viewModel.Order.Status = statusBox?.SelectedItem?.ToString() ?? "Новый";
            
            var pickupBox = this.FindControl<ComboBox>("PickupPointBox");
            var selectedPickup = pickupBox?.SelectedItem as PickupPoint;
            _viewModel.Order.PickupPointId = selectedPickup?.Id;
            
            _viewModel.Order.DeliveryDate = null;
            
            if (!_viewModel.Validate(out string errorMessage))
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", errorMessage, ButtonEnum.Ok);
                await box.ShowAsync();
                return;
            }
            
            _viewModel.SaveOrder();
            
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
}