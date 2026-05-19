using System.Collections.ObjectModel;
using System.Collections.Generic;
using demo.Models;
using demo.ViewModels;
using System;

namespace demo.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<ProductViewModel> Products { get; } = new();
        
        private ProductViewModel? _selectedProduct;
        public ProductViewModel? SelectedProduct
        {
            get => _selectedProduct;
            set => Set(ref _selectedProduct, value);
        }

        public string UserName { get; }
        public string UserRole { get; }

        public bool IsAdmin => UserRole == "Администратор";
        public bool IsManager => UserRole == "Менеджер";
        public bool IsClient => UserRole == "Авторизированный клиент";
        public bool IsGuest => UserRole == "Guest";

        // ========== ДЛЯ ФИЛЬТРАЦИИ И СОРТИРОВКИ ==========
        
        public List<string> Categories { get; set; } = new() { "Все" };
        public List<string> SortOptions { get; } = new() 
        { 
            "По умолчанию", 
            "Цена (возр.)", 
            "Цена (убыв.)", 
            "Кол-во (возр.)", 
            "Кол-во (убыв.)", 
            "Скидка (возр.)", 
            "Скидка (убыв.)" 
        };
        public List<string> DiscountRanges { get; } = new() 
        { 
            "Все диапазоны", 
            "0-11.99%", 
            "12-18.99%", 
            "19% и более" 
        };

        private string _selectedCategory = "Все";
        public string SelectedCategory
        {
            get => _selectedCategory;
            set 
            {
                if (_selectedCategory != value)
                {
                    _selectedCategory = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _selectedSort = "По умолчанию";
        public string SelectedSort
        {
            get => _selectedSort;
            set => Set(ref _selectedSort, value);
        }

        private string _selectedDiscountRange = "Все диапазоны";
        public string SelectedDiscountRange
        {
            get => _selectedDiscountRange;
            set => Set(ref _selectedDiscountRange, value);
        }

        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set => Set(ref _searchText, value);
        }

        public MainViewModel(User user)
        {
            UserName = user.FullName ?? "Гость";
            UserRole = user.Role ?? "Guest";
        }
    }
}