using System;
using System.Collections.Generic;
using demo.Models;
using demo.Services;
using demo.ViewModels;

namespace demo.ViewModels
{
    public class AddEditProductViewModel : ViewModelBase
    {
        private Product? _product;
        private bool _isEditMode;

        public Product Product
        {
            get => _product ??= new Product();
            set => Set(ref _product, value);
        }

        public bool IsEditMode
        {
            get => _isEditMode;
            set => Set(ref _isEditMode, value);
        }

        public List<string> Categories { get; set; } = new();
        public List<string> Suppliers { get; set; } = new();
        public List<string> Manufacturers { get; set; } = new();

        public AddEditProductViewModel(Product product)
        {
            Product = product;
            IsEditMode = product.Id > 0; // Если Id > 0, значит редактирование
            LoadLists();
        }

        private void LoadLists()
        {
            Categories = DatabaseHelper.GetCategories();
            Suppliers = DatabaseHelper.GetSuppliers();
            Manufacturers = DatabaseHelper.GetManufacturers();
            
            if (Categories.Count == 0) 
                Categories = new List<string> { "Велосипед взрослый горный", "Велосипед городской взрослый", "Велосипед детский горный" };
            if (Suppliers.Count == 0) 
                Suppliers = new List<string> { "ВелоСтрана", "Скилс", "ЯндексМаркет", "ПерспективаГрупп" };
            if (Manufacturers.Count == 0) 
                Manufacturers = new List<string> { "Slash", "Skill bike", "Shimano", "NEXT", "Aero", "Fizard", "kari" };
        }

        public bool Validate(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(Product.Article))
            {
                errorMessage = "Артикул не может быть пустым";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Product.Name))
            {
                errorMessage = "Наименование товара не может быть пустым";
                return false;
            }
            if (Product.Price < 0)
            {
                errorMessage = "Цена не может быть отрицательной";
                return false;
            }
            if (Product.StockQuantity < 0)
            {
                errorMessage = "Количество на складе не может быть отрицательным";
                return false;
            }
            if (Product.Discount < 0 || Product.Discount > 100)
            {
                errorMessage = "Скидка должна быть в диапазоне 0-100%";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        public void SaveProduct()
        {
            if (IsEditMode)
            {
                DatabaseHelper.UpdateProduct(Product);
            }
            else
            {
                DatabaseHelper.AddProduct(Product);
            }
        }
    }
}