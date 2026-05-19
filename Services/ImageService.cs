using System;
using System.IO;
using Avalonia.Media.Imaging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace demo.Services
{
    public static class ImageService
    {
        private const int TargetWidth = 300;
        private const int TargetHeight = 200;
        private static readonly string _imagesPath;

        static ImageService()
        {
            // Путь к папке Assets
            _imagesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
            
            if (!Directory.Exists(_imagesPath))
            {
                Directory.CreateDirectory(_imagesPath);
            }
        }

        // Сохранение изображения
        public static string SaveImage(Stream imageStream, string originalFileName)
        {
            try
            {
                string extension = Path.GetExtension(originalFileName);
                string fileName = $"{Guid.NewGuid()}{extension}";
                string fullPath = Path.Combine(_imagesPath, fileName);

                using var image = Image.Load(imageStream);
                image.Mutate(x => x.Resize(TargetWidth, TargetHeight));
                image.Save(fullPath);

                return fileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SaveImage error: {ex.Message}");
                return string.Empty;
            }
        }

        // Удаление изображения
        public static void DeleteImage(string? fileName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName)) return;
                
                string fullPath = Path.Combine(_imagesPath, fileName);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeleteImage error: {ex.Message}");
            }
        }

        // Загрузка изображения из файла
        public static Bitmap? LoadImage(string fileName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName)) return null;
                
                string fullPath = Path.Combine(_imagesPath, fileName);
                
                if (File.Exists(fullPath))
                {
                    using var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
                    return new Bitmap(fileStream);
                }
                else
                {
                    string altPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", fileName);
                    if (File.Exists(altPath))
                    {
                        using var fileStream = new FileStream(altPath, FileMode.Open, FileAccess.Read);
                        return new Bitmap(fileStream);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LoadImage error: {ex.Message}");
            }
            return null;
        }
        
        // Получение пути к изображению
        public static string GetImagePath(string fileName)
        {
            return string.IsNullOrEmpty(fileName) ? string.Empty : Path.Combine(_imagesPath, fileName);
        }
    }
}