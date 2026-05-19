using System;
using Avalonia.Media;
using demo.Models;
using demo.ViewModels;

namespace demo.ViewModels
{
    public class OrderViewModel : ViewModelBase
    {
        public Order Order { get; }

        public int Id => Order.Id;
        public int OrderNumber => Order.OrderNumber;
        public string OrderDetails => Order.OrderDetails;
        public DateTime OrderDate => Order.OrderDate;
        public DateTime? DeliveryDate => Order.DeliveryDate;
        public string UserFullName => Order.UserFullName;
        public string PickupCode => Order.PickupCode;
        public string Status => Order.Status;
        public string? PickupPointAddress => Order.PickupPoint?.Address ?? "Не указан";

        public string OrderDateText => OrderDate.ToString("dd.MM.yyyy");
        public string DeliveryDateText => DeliveryDate?.ToString("dd.MM.yyyy") ?? "Не доставлен";
        
        public IBrush StatusColor => Status == "Завершен" ? Brushes.Green : Brushes.Orange;

        public OrderViewModel(Order order)
        {
            Order = order;
        }
    }
}