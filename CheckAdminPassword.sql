-- =============================================
-- Script: Kiểm tra password hash của Admin
-- =============================================

USE HSVHousingDB;
GO

-- Kiểm tra password hash hiện tại
SELECT 
    UserID,
    FullName,
    Email,
    PasswordHash,
    LEN(PasswordHash) AS HashLength,
    LEFT(PasswordHash, 4) AS HashPrefix,
    RoleID,
    IsActive
FROM Users
WHERE Email = 'admin@hsvhousing.com';

-- BCrypt hash phải:
-- - Bắt đầu bằng $2a$ hoặc $2b$ hoặc $2y$
-- - Có độ dài khoảng 60 ký tự
-- - Format: $2a$[cost]$[22-character salt][31-character hash]

PRINT '';
PRINT '========================================';
PRINT 'Kiểm tra format BCrypt:';
PRINT '- Hash phải bắt đầu bằng $2a$ hoặc $2b$';
PRINT '- Độ dài khoảng 60 ký tự';
PRINT '========================================';
GO
