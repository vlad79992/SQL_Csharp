using System.Text.Json;
using System.IO;
using System.Text.Json.Serialization;

public static class DatabaseInitializeer
{
    public static void InitializeData(AppDbContext context)
    {
        if (!context.Users.Any())
        {
            InitializeUsers(context);
        }

        if (!context.PickupPoints.Any())
        {
            InitializePickupPoints(context);
        }

        if (!context.Products.Any())
        {
            InitializeProducts(context);
        }

        if (!context.Orders.Any())
        {
            InitializeOrders(context);
        }
    }

    private static void InitializeUsers(AppDbContext context)
    {
        try
        {
            var json = File.ReadAllText(@"C:\dev\SQL_test\data\Users.json");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var userData = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(json, options);

            if (userData != null)
            {
                var users = new List<User>();
                foreach (var user in userData)
                {
                    users.Add(new User
                    {
                        Role = user["Роль сотрудника"].GetString() ?? "Не указано",
                        FullName = user["ФИО"].GetString() ?? "Не указано",
                        Login = user["Логин"].GetString() ?? "Не указано",
                        Password = user["Пароль"].GetString() ?? "Не указано"
                    });
                }

                context.Users.AddRange(users);
                context.SaveChanges();
                Console.WriteLine($"Загружено: {users.Count}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при загрузке: {ex.Message}");
        }
    }

    private static void InitializePickupPoints(AppDbContext context)
    {
        try
        {
            var json = File.ReadAllText(@"C:\dev\SQL_test\data\PickupPoints.json");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var pointData = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(json, options);

            if (pointData != null)
            {
                var points = new List<PickupPoint>();
                foreach (var user in pointData)
                {
                    points.Add(new PickupPoint
                    {
                        Address = user["Адрес"].GetString() ?? "Не указано",
                    });
                }

                context.PickupPoints.AddRange(points);
                context.SaveChanges();
                Console.WriteLine($"Загружено: {points.Count}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при загрузке: {ex.Message}");
        }
    }

    private static void InitializeProducts(AppDbContext context)
    {
        try
        {
            var json = File.ReadAllText(@"C:\dev\SQL_test\data\OrderItems.json");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var productData = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(json, options);

            if (productData != null)
            {
                var products = new List<Product>();
                foreach (var item in productData)
                {
                    products.Add(new Product
                    {
                        Article = item["Артикул"].GetString() ?? Guid.NewGuid().ToString().Substring(0, 10).ToUpper(),
                        Name = item["Наименование товара"].GetString() ?? "Не указано",
                        Unit = item["Единица измерения"].GetString() ?? "шт.",
                        Price = item["Цена"].GetDecimal(),
                        Supplier = item["Поставщик"].GetString() ?? "Не указано",
                        Manufacturer = item["Производитель"].GetString() ?? "Не указано",
                        Category = item["Категория товара"].GetString() ?? "Не указано",
                        Discount = item["Действующая скидка"].GetInt32(),
                        StockQuantity = item["Кол-во на складе"].GetInt32(),
                        Description = item["Описание товара"].GetString(),
                        PhotoPath = item["Фото"].GetString()
                    });
                }

                context.Products.AddRange(products);
                context.SaveChanges();
                Console.WriteLine($"Загружено: {products.Count}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при загрузке: {ex.Message}");
        }
    }

    private static void InitializeOrders(AppDbContext context)
    {
        //try
        //{
            var json = File.ReadAllText(@"C:\dev\SQL_test\data\Orders.json");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var orderData = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(json, options);

            if (orderData != null)
            {
                var orders = new List<Order>();
                var orderItems = new List<OrderItem>();

                foreach (var item in orderData)
                {
                    Order order = new();
                    try
                    {
                        order = new()
                        {
                            OrderId = item["Номер заказа"].GetInt32(),
                            OrderDate = DateTime.FromOADate(item["Дата заказа"].GetInt32()),
                            DeliveryDate = DateTime.FromOADate(item["Дата доставки"].GetInt32()),
                            PickupPointId = item["Адрес пункта выдачи"].GetInt32(),
                            CustomerFullName = item["ФИО авторизированного клиента"].GetString() ?? "Не указано",
                            PickupCode = item["Код для получения"].GetInt32(),
                            Status = item["Статус заказа"].GetString() ?? "Новый"
                        };
                    }

                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        continue;
                    }
                    orders.Add(order);

                    var orderItemsString = item["Артикул заказа"].GetString();
                    if (!string.IsNullOrEmpty(orderItemsString))
                    {
                        var itemsParts = orderItemsString.Split(',', StringSplitOptions.RemoveEmptyEntries);
                        for (int i = 0; i < itemsParts.Length; i += 2)
                        {
                            if (i + 1 >= itemsParts.Length) break;

                            var article = itemsParts[i].Trim();
                            if (int.TryParse(itemsParts[i + 1].Trim(), out int quantity))
                            {
                                orderItems.Add(new OrderItem
                                {
                                    OrderId = order.OrderId,
                                    ProductArticle = article,
                                    Quantity = quantity
                                });
                            }
                        }
                    }
                }

                context.Orders.AddRange(orders);
                context.OrderItems.AddRange(orderItems);
                context.SaveChanges();
                Console.WriteLine($"Загружено заказов: {orders.Count}");
                Console.WriteLine($"Загружено позиций заказов: {orderItems.Count}");
            }
        //}
        //catch (Exception ex)
        //{
        //    Console.WriteLine($"Ошибка при загрузке заказов: {ex.Message}");
        //}
    }
}