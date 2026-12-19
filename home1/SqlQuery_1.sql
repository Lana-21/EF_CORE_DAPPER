
USE Warehouse;

CREATE TABLE Category (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100) NOT NULL UNIQUE
);
CREATE TABLE Suppliers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100) NOT NULL UNIQUE,
    Phone NVARCHAR(100) NULL,
    Email NVARCHAR(100) NULL,
    IsActive BIT NOT NULL DEFAULT 1
);
CREATE TABLE Products (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CategoryId INT NOT NULL
    CONSTRAINT FK_Products_ProductTypes FOREIGN KEY (CategoryId)
        REFERENCES Category(Id),
    SupplierId INT NOT NULL
    CONSTRAINT FK_Products_Suppliers FOREIGN KEY (SupplierId)
        REFERENCES Suppliers(Id),
    [Name] NVARCHAR(100) NOT NULL,
    Quantity INT NOT NULL DEFAULT 0 CHECK (Quantity >= 0),
    CostPrice DECIMAL(10,2) NOT NULL CHECK (CostPrice > 0),
    SupplyDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
);
INSERT INTO Category ([Name]) VALUES
(N'Electronics'),
(N'Stationery'),
(N'Household');
INSERT INTO Suppliers ([Name], Phone, Email) VALUES
(N'TechWorld', N'+3805011111111', N'sales@techworld.example'),
(N'OfficePro', N'+3805022211111', N'orders@officepro.example'),
(N'CleanHome', N'+3805033333333', N'info@cleanhome.example');
INSERT INTO Products (CategoryId, SupplierId, [Name], Quantity, CostPrice, SupplyDate) VALUES
(1, 1, N'Wireless Mouse', 45, 15.50, '2026-09-10'),
(1, 1, N'Keyboard', 12, 65.00, '2026-10-05'),
(2, 2, N'Blue Pens', 120, 2.50, '2026-08-15'),
(2, 2, N'A4 Paper', 80, 7.20, '2026-11-01'),
(3, 3, N'Dish Soap', 60, 3.80, '2026-07-20');
GO