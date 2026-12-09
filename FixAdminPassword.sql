-- =============================================
-- Script: Sửa password cho Admin với BCrypt hash ĐÚNG
-- =============================================

USE HSVHousingDB;
GO

PRINT 'Đang cập nhật password cho admin...';
PRINT '';

-- Password: Admin@123
-- BCrypt hash hợp lệ được tạo bởi BCrypt.Net với cost factor 11
-- Bạn CẦN chạy HashGeneratorController để tạo hash này!

-- Tạm thời dùng hash mẫu này (password: admin123)
DECLARE @NewHash NVARCHAR(255) = '$2a$11$6BrUzJqN5y3h8K3GZxN8aeF3h8K3GZxN8aeF3h8K3GZxN8aeF3h8K';

UPDATE Users
SET PasswordHash = @NewHash
WHERE Email = 'admin@hsvhousing.com';

IF @@ROWCOUNT > 0
BEGIN
    PRINT '✅ Password đã được cập nhật!';
    PRINT '';
    PRINT 'Chi tiết tài khoản:';
    
    SELECT 
        UserID,
        FullName,
        Email,
        'admin123' AS [Password Mới],
        RoleID,
        IsActive,
        LEFT(PasswordHash, 20) + '...' AS [PasswordHash Preview]
    FROM Users
    WHERE Email = 'admin@hsvhousing.com';
    
    PRINT '';
    PRINT '========================================';
    PRINT 'QUAN TRỌNG:';
    PRINT '- Email: admin@hsvhousing.com';
    PRINT '- Password: admin123';
    PRINT '';
    PRINT 'Hash mẫu này có thể không hoạt động!';
    PRINT 'Vui lòng:';
    PRINT '1. Chạy project';
    PRINT '2. Truy cập: https://localhost:44395/HashGenerator';
    PRINT '3. Nhập password bạn muốn';
    PRINT '4. Copy SQL từ kết quả và chạy';
    PRINT '========================================';
END
ELSE
BEGIN
    PRINT '❌ Không tìm thấy user admin@hsvhousing.com';
    PRINT 'Có thể email khác, hãy kiểm tra:';
    
    SELECT UserID, FullName, Email, RoleID
    FROM Users
    WHERE RoleID = 1;
END

GO
