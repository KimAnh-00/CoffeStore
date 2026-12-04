USE CoffeStore;
GO

-- Xóa các bảng cũ theo thứ tự (Xóa bảng có khóa ngoại trước để không bị lỗi ràng buộc)
IF OBJECT_ID('BillInfo', 'U') IS NOT NULL DROP TABLE BillInfo;
IF OBJECT_ID('Bill', 'U') IS NOT NULL DROP TABLE Bill;
IF OBJECT_ID('Food', 'U') IS NOT NULL DROP TABLE Food;
IF OBJECT_ID('FoodType', 'U') IS NOT NULL DROP TABLE FoodType;
IF OBJECT_ID('Account', 'U') IS NOT NULL DROP TABLE Account;
IF OBJECT_ID('Employee', 'U') IS NOT NULL DROP TABLE Employee;
GO

-- 1. Tạo bảng Account (Cho AccountRepository.cs)
CREATE TABLE Account (
    UserName NVARCHAR(100) PRIMARY KEY,
    Password NVARCHAR(1000) NOT NULL,
    DisplayName NVARCHAR(100) NOT NULL,
    Type INT NOT NULL DEFAULT 0
);

-- 2. Tạo bảng FoodType (Cho FoodTypeRepo.cs)
CREATE TABLE FoodType (
    id INT PRIMARY KEY IDENTITY(1,1),
    name NVARCHAR(100) NOT NULL
);

-- 3. Tạo bảng Food (Cho FoodRepo.cs)
CREATE TABLE Food (
    id INT PRIMARY KEY IDENTITY(1,1),
    name NVARCHAR(100) NOT NULL,
    idType INT NOT NULL,
    price FLOAT NOT NULL DEFAULT 0,
    imagePath NVARCHAR(255),
    FOREIGN KEY (idType) REFERENCES FoodType(id)
);

-- 4. Tạo bảng Employee (Cho EmployeeRepo.cs)
CREATE TABLE Employee (
    id INT PRIMARY KEY IDENTITY(1,1),
    name NVARCHAR(100) NOT NULL,
    birthDay DATE,
    cccd NVARCHAR(20),
    phoneNumber NVARCHAR(20),
    address NVARCHAR(255)
);

-- 5. Tạo bảng Bill
CREATE TABLE Bill (
    id INT PRIMARY KEY IDENTITY(1,1),
    DateCheckIn DATE NOT NULL DEFAULT GETDATE(),
    status INT NOT NULL DEFAULT 0,
    totalPrice FLOAT DEFAULT 0
);

-- 6. Tạo bảng BillInfo
CREATE TABLE BillInfo (
    id INT PRIMARY KEY IDENTITY(1,1),
    idBill INT NOT NULL,
    idFood INT NOT NULL,
    count INT NOT NULL DEFAULT 0,
    FOREIGN KEY (idBill) REFERENCES Bill(id),
    FOREIGN KEY (idFood) REFERENCES Food(id)
);
GO

-- CHÈN DỮ LIỆU MẪU
INSERT INTO Account VALUES ('admin', '123', N'Quản trị viên', 1);
INSERT INTO FoodType (name) VALUES (N'Cà phê'), (N'Trà sữa');
INSERT INTO Food (name, idType, price, imagePath) VALUES (N'Cà phê đen', 1, 20000, 'caphe.jpg');
GO