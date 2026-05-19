using System;
using System.Collections.Generic;
using System.Linq;
using demo.Models;
using Microsoft.EntityFrameworkCore;
using demo.Data;

namespace demo.Services
{
    public static class DatabaseHelper
    {
        public static void InitializeDatabase()
        {
            try
            {
                using var context = new AppDbContext();
                context.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database initialization error: {ex.Message}");
            }
        }

        // Аутентификация
        
        public static User? Authenticate(string login, string password)
        {
            try
            {
                using var context = new AppDbContext();
                return context.Users
                    .FirstOrDefault(u => u.Login == login && u.Password == password);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Authenticate error: {ex.Message}");
                return null;
            }
        }

        // Товары
        
        // Получение всех товаров
        public static List<Product> GetProducts()
        {
            try
            {
                using var context = new AppDbContext();
                return context.Products.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetProducts error: {ex.Message}");
                return new List<Product>();
            }
        }

        public static List<Product> GetProductsWithFilter(string? search, string? category, string? sortBy, string? discountRange)
        {
            try
            {
                using var context = new AppDbContext();
                var query = context.Products.AsQueryable();

                // Поиск
                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    query = query.Where(p => 
                        (p.Name != null && p.Name.ToLower().Contains(search)) || 
                        (p.Article != null && p.Article.ToLower().Contains(search)) ||
                        (p.Description != null && p.Description.ToLower().Contains(search)) ||
                        (p.Manufacturer != null && p.Manufacturer.ToLower().Contains(search)) ||
                        (p.Supplier != null && p.Supplier.ToLower().Contains(search)) ||
                        (p.Category != null && p.Category.ToLower().Contains(search)));
                }

                // Фильтр по категории
                if (!string.IsNullOrEmpty(category))
                {
                    query = query.Where(p => p.Category == category);
                }

                // Фильтр по диапазону скидки
                if (!string.IsNullOrEmpty(discountRange) && discountRange != "Все диапазоны")
                {
                    if (discountRange == "0-11.99%")
                        query = query.Where(p => p.Discount >= 0 && p.Discount <= 11.99m);
                    else if (discountRange == "12-18.99%")
                        query = query.Where(p => p.Discount >= 12 && p.Discount <= 18.99m);
                    else if (discountRange == "19% и более")
                        query = query.Where(p => p.Discount >= 19);
                }

                // Сортировка
                query = sortBy switch
                {
                    "Цена (возр.)" => query.OrderBy(p => p.Price),
                    "Цена (убыв.)" => query.OrderByDescending(p => p.Price),
                    "Кол-во (возр.)" => query.OrderBy(p => p.StockQuantity),
                    "Кол-во (убыв.)" => query.OrderByDescending(p => p.StockQuantity),
                    "Скидка (возр.)" => query.OrderBy(p => p.Discount),
                    "Скидка (убыв.)" => query.OrderByDescending(p => p.Discount),
                    _ => query.OrderBy(p => p.Id)
                };

                var result = query.ToList();
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetProductsWithFilter error: {ex.Message}");
                return new List<Product>();
            }
        }

        // Добавление товара
        public static void AddProduct(Product product)
        {
            try
            {
                using var context = new AppDbContext();
                context.Products.Add(product);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AddProduct error: {ex.Message}");
                throw;
            }
        }

        // Обновление товара
        public static void UpdateProduct(Product product)
        {
            try
            {
                using var context = new AppDbContext();
                context.Products.Update(product);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateProduct error: {ex.Message}");
                throw;
            }
        }

        // Удаление товара
        public static void DeleteProduct(int productId)
        {
            try
            {
                using var context = new AppDbContext();
                
                var product = context.Products.Find(productId);
                if (product != null)
                {
                    context.Products.Remove(product);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeleteProduct error: {ex.Message}");
                throw;
            }
        }

        // Проверка, есть ли товар в заказах
        public static bool IsProductInOrders(int productId)
        {
            using var context = new AppDbContext();
            return context.OrderProducts.Any(op => op.ProductId == productId);
        }

        // Заказы
        
        public static List<Order> GetOrders()
        {
            try
            {
                using var context = new AppDbContext();
                return context.Orders
                    .Include(o => o.PickupPoint)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetOrders error: {ex.Message}");
                return new List<Order>();
            }
        }

        public static void AddOrder(Order order)
        {
            try
            {
                using var context = new AppDbContext();
                context.Orders.Add(order);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AddOrder error: {ex.Message}");
                throw;
            }
        }

        public static void UpdateOrder(Order order)
        {
            try
            {
                using var context = new AppDbContext();
                context.Orders.Update(order);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateOrder error: {ex.Message}");
                throw;
            }
        }

        public static void DeleteOrder(int orderId)
        {
            try
            {
                using var context = new AppDbContext();
                var order = context.Orders.Find(orderId);
                if (order != null)
                {
                    context.Orders.Remove(order);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeleteOrder error: {ex.Message}");
                throw;
            }
        }

        // Пункты выдачи
        
        public static List<PickupPoint> GetPickupPoints()
        {
            try
            {
                using var context = new AppDbContext();
                return context.PickupPoints.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetPickupPoints error: {ex.Message}");
                return new List<PickupPoint>();
            }
        }

        // Получение категорий для списка
        public static List<string> GetCategories()
        {
            try
            {
                using var context = new AppDbContext();
                var categories = context.Products
                    .Select(p => p.Category)
                    .Where(c => c != null && c != string.Empty)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();
                
                if (categories.Count == 0)
                {
                    categories = new List<string> 
                    { 
                        "Велосипед взрослый горный",
                        "Велосипед городской взрослый",
                        "Велосипед городской подростковый",
                        "Велосипед детский горный",
                        "Велосипед детский городской"
                    };
                }
                
                return categories;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetCategories error: {ex.Message}");
                return new List<string> 
                { 
                    "Велосипед взрослый горный",
                    "Велосипед городской взрослый",
                    "Велосипед городской подростковый",
                    "Велосипед детский горный",
                    "Велосипед детский городской"
                };
            }
        }

        // Получение поставщиков для списка
        public static List<string> GetSuppliers()
        {
            try
            {
                using var context = new AppDbContext();
                return context.Products
                    .Select(p => p.Supplier)
                    .Where(s => !string.IsNullOrEmpty(s))
                    .Distinct()
                    .OrderBy(s => s)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetSuppliers error: {ex.Message}");
                return new List<string>();
            }
        }

        // Получение производителей для списка
        public static List<string> GetManufacturers()
        {
            try
            {
                using var context = new AppDbContext();
                return context.Products
                    .Select(p => p.Manufacturer)
                    .Where(m => !string.IsNullOrEmpty(m))
                    .Distinct()
                    .OrderBy(m => m)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetManufacturers error: {ex.Message}");
                return new List<string>();
            }
        }
    }
}