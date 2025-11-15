-- Таблица пользователей
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Role NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    Login NVARCHAR(100) NOT NULL,
    Password NVARCHAR(100) NOT NULL
);
GO

-- Таблица пунктов выдачи
CREATE TABLE PickupPoints (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Address NVARCHAR(200) NOT NULL
);
GO

-- Таблица товаров
CREATE TABLE Products (
    Article NVARCHAR(10) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Unit NVARCHAR(20) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    Supplier NVARCHAR(100) NOT NULL,
    Manufacturer NVARCHAR(100) NOT NULL,
    Category NVARCHAR(100) NOT NULL,
    Discount INT NOT NULL,
    StockQuantity INT NOT NULL,
    Description NVARCHAR(MAX),
    PhotoPath NVARCHAR(100)
);
GO

-- Таблица заказов
CREATE TABLE Orders (
    OrderId INT PRIMARY KEY,
    OrderDate DATETIME NOT NULL,
    DeliveryDate DATETIME NOT NULL,
    PickupPointId INT NOT NULL,
    CustomerFullName NVARCHAR(200) NOT NULL,
    PickupCode INT NOT NULL,
    Status NVARCHAR(50) NOT NULL,
    FOREIGN KEY (PickupPointId) REFERENCES PickupPoints(Id)
);
GO

-- Таблица позиций заказов
CREATE TABLE OrderItems (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    ProductArticle NVARCHAR(10) NOT NULL,
    Quantity INT NOT NULL,
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    FOREIGN KEY (ProductArticle) REFERENCES Products(Article)
);
GO