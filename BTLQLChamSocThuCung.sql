-- Tạo Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'PetAppDB')
BEGIN
    CREATE DATABASE PetAppDB;
END
GO

USE PetAppDB;
GO

-- Tạo bảng Pets khớp với giao diện của bạn
CREATE TABLE Pets (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,    -- Tên
    Species NVARCHAR(50),           -- Loài
    Age INT,                        -- Tuổi
    Weight FLOAT,                   -- Cân nặng
    Description NVARCHAR(MAX)       -- Mô tả thêm (nếu cần)
);
GO

-- Thêm dữ liệu mẫu để trang web không bị trống
INSERT INTO Pets (Name, Species, Age, Weight)
VALUES (N'Lulu', N'Poodle', 2, 5.2),
       (N'Mimi', N'Mèo Anh', 1, 3.5);
GO