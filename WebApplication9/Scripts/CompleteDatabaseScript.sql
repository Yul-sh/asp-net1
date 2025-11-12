CREATE DATABASE AuthDB;
USE AuthDB;

CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Login NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL DEFAULT 'User'
);

CREATE TABLE Products (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    Price DECIMAL(18,2) NOT NULL,
    ImageUrl NVARCHAR(255),
    Category NVARCHAR(50),
    Stock INT NOT NULL DEFAULT 0,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);

INSERT INTO Products (Name, Description, Price, ImageUrl, Category, Stock) VALUES
('Ноутбук ASUS', 'Мощный ноутбук для работы и игр', 59999.00, NULL, 'Электроника', 10),
('Смартфон Samsung', 'Современный смартфон с отличной камерой', 34999.00, NULL, 'Электроника', 15),
('Наушники Sony', 'Беспроводные наушники с шумоподавлением', 8999.00, NULL, 'Электроника', 20),
('Клавиатура Logitech', 'Механическая клавиатура для геймеров', 4999.00, NULL, 'Компьютеры', 25),
('Мышь Razer', 'Игровая мышь с RGB подсветкой', 2999.00, NULL, 'Компьютеры', 30),
('Монитор LG', '27-дюймовый монитор 4K', 24999.00, NULL, 'Компьютеры', 12),
('Планшет iPad', 'Планшет Apple для работы и творчества', 44999.00, NULL, 'Электроника', 8),
('Часы Apple Watch', 'Умные часы с функциями фитнеса', 29999.00, NULL, 'Электроника', 18);

SELECT * FROM Users;
SELECT * FROM Products;
GO
