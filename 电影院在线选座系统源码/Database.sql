-- 创建数据库
CREATE DATABASE CinemaBookDB;
GO
USE CinemaBookDB;
GO

-- 用户表
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL,
    Phone NVARCHAR(20),
    Role INT DEFAULT 0,  -- 0普通用户 1管理员
    CreateTime DATETIME DEFAULT GETDATE()
);

-- 插入默认管理员 admin/123456
INSERT INTO Users (Username, Password, Role) VALUES ('admin', '123456', 1);

-- 电影表
CREATE TABLE Movies (
    MovieId INT PRIMARY KEY IDENTITY(1,1),
    MovieName NVARCHAR(100) NOT NULL,
    Duration INT NOT NULL,  -- 时长(分钟)
    Price DECIMAL(10,2) NOT NULL,
    CreateTime DATETIME DEFAULT GETDATE()
);

-- 场次表
CREATE TABLE Shows (
    ShowId INT PRIMARY KEY IDENTITY(1,1),
    MovieId INT FOREIGN KEY REFERENCES Movies(MovieId),
    ShowTime DATETIME NOT NULL,
    Hall NVARCHAR(50) NOT NULL  -- 影厅
);

-- 订单表
CREATE TABLE Orders (
    OrderId INT PRIMARY KEY IDENTITY(1,1),
    ShowId INT FOREIGN KEY REFERENCES Shows(ShowId),
    SeatNo NVARCHAR(10) NOT NULL,  -- 座位号如 A1, B2
    CustomerName NVARCHAR(50),
    Phone NVARCHAR(20),
    OrderTime DATETIME DEFAULT GETDATE(),
    Status INT DEFAULT 1  -- 1已预订 0已取消
);

-- 插入测试数据
INSERT INTO Movies (MovieName, Duration, Price) VALUES 
(N'流浪地球2', 173, 45.00),
(N'满江红', 159, 42.00),
(N'熊出没', 100, 35.00);

INSERT INTO Shows (MovieId, ShowTime, Hall) VALUES
(1, '2026-01-02 10:00', N'1号厅'),
(1, '2026-01-02 14:00', N'2号厅'),
(2, '2026-01-02 11:00', N'3号厅');
