using System;
using System.Collections.Generic;
using demo.Models;
using demo.Services;
using demo.ViewModels;

namespace demo.ViewModels
{
    public class AddEditOrderViewModel : ViewModelBase
    {
        private Order? _order;
        private bool _isEditMode;

        public Order Order
        {
            get => _order ??= new Order();
            set => Set(ref _order, value);
        }

        public bool IsEditMode
        {
            get => _isEditMode;
            set => Set(ref _isEditMode, value);
        }

        public List<PickupPoint> PickupPoints { get; set; } = new();
        public List<string> Statuses { get; } = new() { "Новый", "Завершен" };

        public AddEditOrderViewModel()
        {
            IsEditMode = false;
            Order = new Order
            {
                OrderDate = DateTime.Today,
                Status = "Новый"
            };
            LoadPickupPoints();
        }

        public AddEditOrderViewModel(Order order)
        {
            IsEditMode = true;
            Order = order;
            LoadPickupPoints();
        }

        private void LoadPickupPoints()
        {
            PickupPoints = DatabaseHelper.GetPickupPoints();
        }

        public bool Validate(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(Order.OrderDetails))
            {
                errorMessage = "Детали заказа не могут быть пустыми";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Order.UserFullName))
            {
                errorMessage = "ФИО клиента не может быть пустым";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Order.PickupCode))
            {
                errorMessage = "Код получения не может быть пустым";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        public void SaveOrder()
        {
            if (IsEditMode)
            {
                DatabaseHelper.UpdateOrder(Order);
            }
            else
            {
                // Генерируем номер заказа
                Order.OrderNumber = new Random().Next(1000, 9999);
                DatabaseHelper.AddOrder(Order);
            }
        }
    }
}