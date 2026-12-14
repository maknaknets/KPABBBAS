USE master;
GO

IF DB_ID(N'DB_Cargo') IS NOT NULL
BEGIN
    ALTER DATABASE DB_Cargo SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE DB_Cargo;
END
GO

CREATE DATABASE DB_Cargo;
GO

USE DB_Cargo;
GO

CREATE TABLE [Role] (
    ID INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(30) NOT NULL,
    CONSTRAINT PK_Role PRIMARY KEY (ID),
    CONSTRAINT UQ_Role_Name UNIQUE (Name)
);
GO

CREATE TABLE Users (
    ID INT IDENTITY(1,1) NOT NULL,
    Login NVARCHAR(30) NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    RoleID INT NOT NULL,
    FIO NVARCHAR(100) NOT NULL,
    Photo NVARCHAR(200) NULL,
    CreatedAt DATE NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (CAST(GETDATE() AS DATE)),
    CONSTRAINT PK_Users PRIMARY KEY (ID),
    CONSTRAINT UQ_Users_Login UNIQUE (Login),
    CONSTRAINT CK_Users_Login CHECK (LEN(Login) >= 3),
    CONSTRAINT CK_Users_FIO CHECK (LEN(FIO) >= 3),
    CONSTRAINT FK_Users_Role FOREIGN KEY (RoleID) REFERENCES [Role](ID)
);
GO

CREATE TABLE Client (
    ID INT IDENTITY(1,1) NOT NULL,
    UserID INT NULL,
    Name NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NULL,
    CONSTRAINT PK_Client PRIMARY KEY (ID),
    CONSTRAINT UQ_Client_Phone UNIQUE (Phone),
    CONSTRAINT CK_Client_Name CHECK (LEN(Name) >= 2),
    CONSTRAINT CK_Client_Phone CHECK (Phone NOT LIKE '%[^0-9+]%' AND LEN(Phone) BETWEEN 11 AND 16),
    CONSTRAINT CK_Client_Email CHECK (Email IS NULL OR Email LIKE '%_@_%._%'),
    CONSTRAINT FK_Client_Users FOREIGN KEY (UserID) REFERENCES Users(ID) ON DELETE SET NULL
);
GO

CREATE UNIQUE INDEX UX_Client_UserID ON Client (UserID) WHERE UserID IS NOT NULL;
GO

CREATE TABLE CargoType (
    ID INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_CargoType PRIMARY KEY (ID),
    CONSTRAINT UQ_CargoType_Name UNIQUE (Name)
);
GO

CREATE TABLE City (
    ID INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_City PRIMARY KEY (ID),
    CONSTRAINT UQ_City_Name UNIQUE (Name)
);
GO

CREATE TABLE [Route] (
    ID INT IDENTITY(1,1) NOT NULL,
    FromCityID INT NOT NULL,
    ToCityID INT NOT NULL,
    DistanceKm INT NOT NULL,
    CONSTRAINT PK_Route PRIMARY KEY (ID),
    CONSTRAINT UQ_Route UNIQUE (FromCityID, ToCityID),
    CONSTRAINT CK_Route_Distance CHECK (DistanceKm BETWEEN 1 AND 10000),
    CONSTRAINT CK_Route_Cities CHECK (FromCityID <> ToCityID),
    CONSTRAINT FK_Route_FromCity FOREIGN KEY (FromCityID) REFERENCES City(ID),
    CONSTRAINT FK_Route_ToCity FOREIGN KEY (ToCityID) REFERENCES City(ID)
);
GO

CREATE TABLE VehicleType (
    ID INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_VehicleType PRIMARY KEY (ID),
    CONSTRAINT UQ_VehicleType_Name UNIQUE (Name)
);
GO

CREATE TABLE Vehicle (
    ID INT IDENTITY(1,1) NOT NULL,
    PlateNumber NVARCHAR(15) NOT NULL,
    VehicleTypeID INT NOT NULL,
    Brand NVARCHAR(50) NOT NULL,
    ProductionYear INT NOT NULL,
    CapacityKg INT NOT NULL,
    CONSTRAINT PK_Vehicle PRIMARY KEY (ID),
    CONSTRAINT UQ_Vehicle_Plate UNIQUE (PlateNumber),
    CONSTRAINT CK_Vehicle_Plate CHECK (LEN(PlateNumber) BETWEEN 8 AND 9),
    CONSTRAINT CK_Vehicle_Year CHECK (ProductionYear BETWEEN 1990 AND 2030),
    CONSTRAINT CK_Vehicle_Capacity CHECK (CapacityKg BETWEEN 100 AND 40000),
    CONSTRAINT FK_Vehicle_VehicleType FOREIGN KEY (VehicleTypeID) REFERENCES VehicleType(ID)
);
GO

CREATE TABLE Driver (
    ID INT IDENTITY(1,1) NOT NULL,
    FIO NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    LicenseNumber NVARCHAR(10) NOT NULL,
    ExperienceYears INT NOT NULL CONSTRAINT DF_Driver_Experience DEFAULT (0),
    CONSTRAINT PK_Driver PRIMARY KEY (ID),
    CONSTRAINT UQ_Driver_Phone UNIQUE (Phone),
    CONSTRAINT UQ_Driver_License UNIQUE (LicenseNumber),
    CONSTRAINT CK_Driver_FIO CHECK (LEN(FIO) >= 3),
    CONSTRAINT CK_Driver_Phone CHECK (Phone NOT LIKE '%[^0-9+]%' AND LEN(Phone) BETWEEN 11 AND 16),
    CONSTRAINT CK_Driver_License CHECK (LicenseNumber NOT LIKE '%[^0-9]%' AND LEN(LicenseNumber) = 10),
    CONSTRAINT CK_Driver_Experience CHECK (ExperienceYears BETWEEN 0 AND 50)
);
GO

CREATE TABLE OrderStatus (
    ID INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(30) NOT NULL,
    CONSTRAINT PK_OrderStatus PRIMARY KEY (ID),
    CONSTRAINT UQ_OrderStatus_Name UNIQUE (Name)
);
GO

CREATE TABLE Shipment (
    ID INT IDENTITY(1,1) NOT NULL,
    ClientID INT NOT NULL,
    CargoTypeID INT NOT NULL,
    RouteID INT NOT NULL,
    VehicleID INT NULL,
    DriverID INT NULL,
    StatusID INT NOT NULL CONSTRAINT DF_Shipment_Status DEFAULT (1),
    CreatedDate DATE NOT NULL CONSTRAINT DF_Shipment_Created DEFAULT (CAST(GETDATE() AS DATE)),
    ShipDate DATE NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Weight INT NOT NULL,
    Price INT NOT NULL,
    CONSTRAINT PK_Shipment PRIMARY KEY (ID),
    CONSTRAINT CK_Shipment_Name CHECK (LEN(Name) >= 2),
    CONSTRAINT CK_Shipment_Weight CHECK (Weight BETWEEN 1 AND 40000),
    CONSTRAINT CK_Shipment_Price CHECK (Price BETWEEN 100 AND 10000000),
    CONSTRAINT CK_Shipment_Dates CHECK (ShipDate >= '2020-01-01' AND ShipDate >= CreatedDate),
    CONSTRAINT FK_Shipment_Client FOREIGN KEY (ClientID) REFERENCES Client(ID),
    CONSTRAINT FK_Shipment_CargoType FOREIGN KEY (CargoTypeID) REFERENCES CargoType(ID),
    CONSTRAINT FK_Shipment_Route FOREIGN KEY (RouteID) REFERENCES [Route](ID),
    CONSTRAINT FK_Shipment_Vehicle FOREIGN KEY (VehicleID) REFERENCES Vehicle(ID) ON DELETE SET NULL,
    CONSTRAINT FK_Shipment_Driver FOREIGN KEY (DriverID) REFERENCES Driver(ID) ON DELETE SET NULL,
    CONSTRAINT FK_Shipment_Status FOREIGN KEY (StatusID) REFERENCES OrderStatus(ID)
);
GO

CREATE INDEX IX_Shipment_ClientID ON Shipment (ClientID);
CREATE INDEX IX_Shipment_ShipDate ON Shipment (ShipDate);
GO

CREATE TABLE Payment (
    ID INT IDENTITY(1,1) NOT NULL,
    ShipmentID INT NOT NULL,
    PayDate DATE NOT NULL CONSTRAINT DF_Payment_Date DEFAULT (CAST(GETDATE() AS DATE)),
    Amount INT NOT NULL,
    Method NVARCHAR(20) NOT NULL,
    CONSTRAINT PK_Payment PRIMARY KEY (ID),
    CONSTRAINT CK_Payment_Amount CHECK (Amount BETWEEN 1 AND 10000000),
    CONSTRAINT CK_Payment_Method CHECK (Method IN (N'Наличные', N'Безналичный', N'Карта')),
    CONSTRAINT FK_Payment_Shipment FOREIGN KEY (ShipmentID) REFERENCES Shipment(ID) ON DELETE CASCADE
);
GO

CREATE INDEX IX_Payment_ShipmentID ON Payment (ShipmentID);
GO

INSERT INTO [Role] (Name) VALUES
(N'Администратор'),
(N'Диспетчер'),
(N'Клиент');
GO

INSERT INTO OrderStatus (Name) VALUES
(N'Новый'),
(N'В пути'),
(N'Доставлен'),
(N'Отменён');
GO

INSERT INTO Users (Login, Password, RoleID, FIO) VALUES
(N'admin', N'3B612C75A7B5048A435FB6EC81E52FF92D6D795A8B5A9C17070F6A63C97A53B2', 1, N'Орлов Сергей Викторович'),
(N'disp1', N'A19569BAD40D33E325D2ED58A9158D0E0E0E89BCD9054BF5A516FB423A7B7286', 2, N'Кузнецова Ирина Павловна'),
(N'disp2', N'A19569BAD40D33E325D2ED58A9158D0E0E0E89BCD9054BF5A516FB423A7B7286', 2, N'Морозов Андрей Николаевич'),
(N'ivanov', N'A61A8ADF60038792A2CB88E670B20540A9D6C2CA204AB754FC768950E79E7D36', 3, N'Иванов Алексей Петрович'),
(N'petrova', N'A61A8ADF60038792A2CB88E670B20540A9D6C2CA204AB754FC768950E79E7D36', 3, N'Петрова Мария Сергеевна'),
(N'sidorov', N'A61A8ADF60038792A2CB88E670B20540A9D6C2CA204AB754FC768950E79E7D36', 3, N'Сидоров Дмитрий Андреевич');
GO

INSERT INTO Client (UserID, Name, Phone, Email) VALUES
(4, N'Иванов Алексей Петрович', N'+79031110001', N'ivanov@mail.ru'),
(5, N'Петрова Мария Сергеевна', N'+79031110002', N'petrova@mail.ru'),
(6, N'Сидоров Дмитрий Андреевич', N'+79031110003', NULL),
(NULL, N'ООО «СтройТорг»', N'+74951110004', N'info@stroytorg.ru'),
(NULL, N'АО «АгроТранс»', N'+74951110005', N'agro@agrotrans.ru'),
(NULL, N'ИП Васильев А.С.', N'+79031110006', NULL),
(NULL, N'ООО «МебельГрад»', N'+78121110007', N'order@mebelgrad.ru'),
(NULL, N'ООО «ТехноМаркет»', N'+74951110008', N'buy@technomarket.ru'),
(NULL, N'ООО «ПромСнаб»', N'+73431110009', NULL),
(NULL, N'ЗАО «ХимПром»', N'+78431110010', N'zakaz@himprom.ru');
GO

INSERT INTO City (Name) VALUES
(N'Москва'),
(N'Санкт-Петербург'),
(N'Казань'),
(N'Нижний Новгород'),
(N'Екатеринбург'),
(N'Новосибирск'),
(N'Самара'),
(N'Ростов-на-Дону'),
(N'Краснодар'),
(N'Воронеж'),
(N'Челябинск'),
(N'Уфа');
GO

INSERT INTO [Route] (FromCityID, ToCityID, DistanceKm) VALUES
(1, 2, 710),
(1, 3, 820),
(1, 4, 420),
(1, 10, 520),
(1, 8, 1080),
(1, 9, 1350),
(1, 5, 1790),
(3, 5, 1000),
(5, 6, 1530),
(7, 3, 350),
(7, 12, 460),
(12, 11, 420),
(9, 8, 270),
(4, 3, 390);
GO

INSERT INTO CargoType (Name) VALUES
(N'Продукты питания'),
(N'Строительные материалы'),
(N'Хрупкие грузы'),
(N'Опасные грузы'),
(N'Негабаритные грузы'),
(N'Бытовая техника'),
(N'Мебель'),
(N'Промышленное оборудование');
GO

INSERT INTO VehicleType (Name) VALUES
(N'Тентованный'),
(N'Рефрижератор'),
(N'Бортовой'),
(N'Цистерна'),
(N'Самосвал'),
(N'Контейнеровоз');
GO

INSERT INTO Vehicle (PlateNumber, VehicleTypeID, Brand, ProductionYear, CapacityKg) VALUES
(N'А123ВС77', 1, N'Volvo', 2019, 20000),
(N'В456КМ78', 2, N'MAN', 2020, 16000),
(N'Е789ОР16', 3, N'КАМАЗ', 2018, 10000),
(N'К321РТ52', 4, N'Scania', 2021, 25000),
(N'М654СУ66', 5, N'КАМАЗ', 2017, 15000),
(N'Н987ХА54', 6, N'DAF', 2022, 28000),
(N'О147ВЕ63', 1, N'Mercedes-Benz', 2020, 18000),
(N'Р258КН61', 1, N'DAF', 2019, 22000),
(N'С369МО23', 3, N'ГАЗ', 2016, 3500),
(N'Т741РС36', 2, N'Hyundai', 2021, 7000);
GO

INSERT INTO Driver (FIO, Phone, LicenseNumber, ExperienceYears) VALUES
(N'Козлов Игорь Васильевич', N'+79161234501', N'4510123456', 15),
(N'Смирнов Олег Петрович', N'+79161234502', N'4511234567', 9),
(N'Попов Виктор Иванович', N'+79161234503', N'4512345678', 22),
(N'Лебедев Артём Сергеевич', N'+79161234504', N'4513456789', 4),
(N'Новиков Денис Алексеевич', N'+79161234505', N'4514567890', 7),
(N'Федоров Максим Олегович', N'+79161234506', N'4515678901', 12),
(N'Волков Павел Дмитриевич', N'+79161234507', N'4516789012', 1),
(N'Зайцев Роман Николаевич', N'+79161234508', N'4517890123', 18);
GO

INSERT INTO Shipment (ClientID, CargoTypeID, RouteID, VehicleID, DriverID, StatusID, CreatedDate, ShipDate, Name, Weight, Price) VALUES
(9, 6, 9, 1, 5, 1, '2026-11-30', '2026-12-14', N'Офисная техника', 1600, 59400),
(2, 8, 7, 8, 2, 3, '2026-10-17', '2026-11-05', N'Генераторы', 12800, 101500),
(9, 8, 5, NULL, NULL, 4, '2026-10-08', '2026-10-27', N'Генераторы', 12100, 66900),
(3, 1, 14, 1, 7, 3, '2026-01-28', '2026-02-04', N'Замороженная рыба', 7200, 26400),
(8, 4, 11, 4, 7, 3, '2026-08-18', '2026-09-07', N'Растворители', 5100, 25700),
(4, 7, 5, 1, 1, 2, '2026-11-15', '2026-12-02', N'Диваны и кресла', 6300, 50400),
(4, 8, 5, 8, 8, 3, '2026-08-26', '2026-09-15', N'Генераторы', 11200, 64000),
(6, 1, 8, 8, 5, 3, '2026-02-21', '2026-03-01', N'Замороженная рыба', 8900, 59100),
(5, 8, 8, 1, 4, 3, '2026-07-11', '2026-07-18', N'Конвейерная линия', 3600, 53900),
(1, 1, 8, 10, 2, 3, '2026-10-24', '2026-11-03', N'Молочная продукция', 3800, 47000),
(6, 1, 3, 7, 8, 3, '2025-12-23', '2026-01-12', N'Овощи и фрукты', 8300, 24300),
(3, 8, 10, 7, 2, 3, '2026-09-17', '2026-09-25', N'Насосное оборудование', 17000, 31400),
(7, 5, 7, NULL, NULL, 1, '2026-11-24', '2026-12-09', N'Строительный кран', 17900, 93100),
(2, 2, 1, 7, 1, 3, '2026-06-17', '2026-07-06', N'Плитка керамическая', 12900, 37300),
(8, 6, 6, 7, 8, 2, '2026-11-24', '2026-12-01', N'Стиральные машины', 4300, 61500),
(6, 7, 8, 1, 2, 3, '2026-10-28', '2026-11-12', N'Офисная мебель', 8700, 62000),
(3, 4, 1, 4, 8, 3, '2026-09-27', '2026-10-15', N'Лакокрасочные материалы', 18500, 46000),
(9, 3, 4, 1, 3, 3, '2026-09-16', '2026-10-01', N'Керамические изделия', 4400, 25900),
(7, 7, 14, 7, 5, 3, '2026-02-05', '2026-02-19', N'Офисная мебель', 7600, 22800),
(8, 5, 13, NULL, NULL, 4, '2026-10-10', '2026-10-27', N'Строительный кран', 16800, 26100),
(8, 6, 8, NULL, NULL, 1, '2026-11-27', '2026-12-08', N'Холодильники', 7100, 59700),
(1, 4, 2, 4, 5, 2, '2026-11-24', '2026-12-02', N'Лакокрасочные материалы', 7900, 51400),
(6, 6, 9, 8, 4, 3, '2026-10-19', '2026-10-30', N'Стиральные машины', 2500, 64700),
(5, 5, 11, 6, 2, 1, '2026-12-14', '2026-12-22', N'Строительный кран', 19400, 39000),
(3, 1, 11, 7, 5, 3, '2026-02-21', '2026-03-05', N'Мясные полуфабрикаты', 10600, 26900),
(5, 3, 2, 8, 7, 2, '2026-11-15', '2026-12-01', N'Стеклянная посуда', 1900, 39200),
(4, 1, 1, 1, 2, 3, '2026-06-03', '2026-06-17', N'Мясные полуфабрикаты', 3900, 42200),
(10, 8, 1, 7, 4, 3, '2026-07-19', '2026-08-04', N'Генераторы', 17500, 50900),
(6, 2, 14, NULL, NULL, 1, '2026-12-06', '2026-12-21', N'Пиломатериалы', 20500, 34300),
(7, 6, 1, 8, 6, 3, '2026-05-28', '2026-06-03', N'Офисная техника', 1200, 34300),
(10, 7, 1, NULL, NULL, 1, '2026-12-02', '2026-12-22', N'Офисная мебель', 4800, 35100),
(10, 2, 2, 1, 3, 3, '2026-02-25', '2026-03-11', N'Арматура', 7100, 50000),
(7, 5, 10, 6, 7, 3, '2026-02-28', '2026-03-15', N'Строительный кран', 5700, 22100),
(4, 7, 13, NULL, NULL, 4, '2026-09-19', '2026-10-09', N'Офисная мебель', 9200, 19000),
(3, 7, 4, 8, 8, 1, '2026-11-24', '2026-12-05', N'Кухонные гарнитуры', 4000, 29700),
(10, 3, 2, 8, 1, 3, '2026-03-31', '2026-04-11', N'Керамические изделия', 4300, 47700),
(1, 6, 11, 7, 1, 3, '2026-04-25', '2026-05-14', N'Стиральные машины', 1200, 21700);
GO

INSERT INTO Payment (ShipmentID, PayDate, Amount, Method) VALUES
(2, '2026-10-18', 50700, N'Безналичный'),
(2, '2026-11-11', 50800, N'Безналичный'),
(4, '2026-01-29', 13200, N'Наличные'),
(4, '2026-02-09', 13200, N'Безналичный'),
(5, '2026-09-08', 25700, N'Безналичный'),
(6, '2026-11-16', 25200, N'Безналичный'),
(7, '2026-09-18', 64000, N'Карта'),
(8, '2026-02-22', 29500, N'Карта'),
(8, '2026-03-06', 29600, N'Безналичный'),
(9, '2026-07-23', 53900, N'Безналичный'),
(10, '2026-11-03', 47000, N'Безналичный'),
(11, '2025-12-24', 12100, N'Карта'),
(11, '2026-01-18', 12200, N'Безналичный'),
(12, '2026-09-18', 15700, N'Карта'),
(12, '2026-09-27', 15700, N'Наличные'),
(13, '2026-11-25', 31000, N'Карта'),
(14, '2026-06-18', 18600, N'Наличные'),
(14, '2026-07-12', 18700, N'Карта'),
(15, '2026-11-25', 30700, N'Наличные'),
(16, '2026-10-29', 31000, N'Наличные'),
(16, '2026-11-17', 31000, N'Наличные'),
(17, '2026-09-28', 23000, N'Карта'),
(17, '2026-10-20', 23000, N'Безналичный'),
(18, '2026-10-04', 25900, N'Безналичный'),
(19, '2026-02-23', 22800, N'Карта'),
(22, '2026-11-25', 25700, N'Карта'),
(23, '2026-10-31', 64700, N'Карта'),
(24, '2026-12-03', 13000, N'Карта'),
(25, '2026-03-05', 26900, N'Карта'),
(26, '2026-11-16', 19600, N'Карта'),
(27, '2026-06-04', 21100, N'Наличные'),
(27, '2026-06-19', 21100, N'Безналичный'),
(28, '2026-08-06', 50900, N'Безналичный'),
(29, '2026-12-03', 11400, N'Безналичный'),
(30, '2026-06-08', 34300, N'Карта'),
(31, '2026-12-03', 11700, N'Карта'),
(32, '2026-03-14', 50000, N'Безналичный'),
(33, '2026-03-01', 11000, N'Карта'),
(33, '2026-03-17', 11100, N'Карта'),
(36, '2026-04-15', 47700, N'Наличные'),
(37, '2026-05-14', 21700, N'Карта');
GO
