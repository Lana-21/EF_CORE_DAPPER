USE Countries;
GO

CREATE TABLE Continents (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100) NOT NULL UNIQUE
);
CREATE TABLE Countries (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ContinentId INT NOT NULL
        CONSTRAINT FK_Countries_Continents FOREIGN KEY (ContinentId)
            REFERENCES Continents(Id),
    [Name] NVARCHAR(100) NOT NULL UNIQUE,
    AreaSqKm DECIMAL(10,2) NOT NULL CHECK (AreaSqKm > 0)
);
CREATE TABLE Cities (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CountryId INT NOT NULL
        CONSTRAINT FK_Cities_Countries FOREIGN KEY (CountryId)
            REFERENCES Countries(Id),
    [Name] NVARCHAR(100) NOT NULL,
    Population INT NOT NULL CHECK (Population >= 0),
    IsCapital BIT NOT NULL DEFAULT 0
);
INSERT INTO Continents ([Name]) VALUES
(N'Europe'),
(N'Asia'),
(N'Africa');
INSERT INTO Countries (ContinentId, [Name], AreaSqKm) VALUES
(1, N'Ukraine', 603549.00),
(1, N'Germany', 357588.00),
(2, N'Japan', 377975.00),
(3, N'Egypt', 1002450.00);
INSERT INTO Cities (CountryId, [Name], Population, IsCapital) VALUES
(1, N'Kyiv', 2950000, 1),
(1, N'Lviv', 717000, 0),
(2, N'Berlin', 3755000, 1),
(2, N'Munich', 1512000, 0),
(3, N'Tokyo', 14094000, 1),
(3, N'Osaka', 2780000, 0),
(4, N'Cairo', 10200000, 1);
GO