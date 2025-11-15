using System;
using System.IO;
using Microsoft.EntityFrameworkCore;

namespace ShoeStoreApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Начало инициализации базы данных...");

            var dataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(dataDirectory);

            using var context = new AppDbContext();

            Console.WriteLine($"Подключение к базе данных: {(context.Database.CanConnect() ? "успешно" : "не удалось")}");

            Console.WriteLine("Загрузка данных из JSON файлов...");
            DatabaseInitializeer.InitializeData(context);

            Console.WriteLine("\nИнициализация базы данных успешно завершена!");
            Console.WriteLine($"Количество пользователей: {context.Users.Count()}");
            Console.WriteLine($"Количество пунктов выдачи: {context.PickupPoints.Count()}");
            Console.WriteLine($"Количество товаров: {context.Products.Count()}");
            Console.WriteLine($"Количество заказов: {context.Orders.Count()}");
            Console.WriteLine($"Количество позиций заказов: {context.OrderItems.Count()}");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}