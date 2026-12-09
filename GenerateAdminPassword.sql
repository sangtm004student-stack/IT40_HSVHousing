-- =============================================
-- Script: Update password cho tài khoản Admin
-- Database: HSVHousingDB
-- =============================================

USE HSVHousingDB;
GO

-- Password: Admin@123
-- BCrypt hash (cost factor 11): $2a$11$8vKZN5F5xYqH3qE4L5xvCOqH6FG8YH2Z3YJ0F5xvCOqH6FG8YH2Z3

-- LƯU Ý: Hash này chỉ là ví dụ, bạn cần generate hash thực từ C# code

-- Cập nhật password cho admin
UPDATE Users
SET PasswordHash = '$2a$11$8vKZN5F5xYqH3qE4L5xvCOqH6FG8YH2Z3YJ0F5xvCOqH6FG8YH2Z3'
WHERE Email = 'admin@hsvhousing.com';

-- Kiểm tra
SELECT UserID, FullName, Email, RoleID, IsActive, PasswordHash
FROM Users
WHERE Email = 'admin@hsvhousing.com';

PRINT 'Password đã được cập nhật!';
PRINT 'Email: admin@hsvhousing.com';
PRINT 'Password: Admin@123';
GO
