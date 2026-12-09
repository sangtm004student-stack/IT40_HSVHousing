CREATE DATABASE HSVHousingDB;
GO

USE HSVHousingDB;
GO

-- 1. Bảng Roles (Vai trò Người dùng)
CREATE TABLE Roles (
    RoleID INT PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(50) NOT NULL UNIQUE -- 'Admin', 'Landlord', 'Student'
);
GO

-- 2. Bảng Users (Người dùng)
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    PhoneNumber VARCHAR(15) NULL,
    AvatarPath VARCHAR(500) NULL, 
    RoleID INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1, -- 1: Hoạt động, 0: Bị khóa
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    LastLogin DATETIME2 NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
);
GO

-- 3. Bảng Districts (Quận/Huyện)
CREATE TABLE Districts (
    DistrictID INT PRIMARY KEY IDENTITY(1,1),
    DistrictName NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- 4. Bảng Wards (Phường/Xã)
CREATE TABLE Wards (
    WardID INT PRIMARY KEY IDENTITY(1,1),
    WardName NVARCHAR(100) NOT NULL,
    DistrictID INT NOT NULL,
    CONSTRAINT FK_Wards_Districts FOREIGN KEY (DistrictID) REFERENCES Districts(DistrictID)
);
GO

-- 5. Bảng Categories (Loại nhà trọ)
CREATE TABLE Categories (
    CategoryID INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL UNIQUE,
    IconPath VARCHAR(500) NULL
);
GO

-- 6. Bảng Listings (Tin đăng Nhà trọ)
CREATE TABLE Listings (
    ListingID INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    Price DECIMAL(18, 0) NOT NULL CHECK (Price > 0), -- Giá thuê > 0
    Area FLOAT NOT NULL CHECK (Area > 0), -- Diện tích > 0
	MaxOccupancy INT NULL, -- Số người ở tối đa
    AddressStreet NVARCHAR(255) NOT NULL, -- Địa chỉ cụ thể (số nhà, tên đường)
    WardID INT NOT NULL,
	CategoryID INT NOT NULL,
    Status INT NOT NULL DEFAULT 0, -- 0: Chờ duyệt, 1: Đã duyệt, 2: Bị từ chối, 3: Đã cho thuê
    UserID INT NOT NULL, -- Chủ trọ đăng tin
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    LastModified DATETIME2 NULL,
    ViewCount INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Listings_Wards FOREIGN KEY (WardID) REFERENCES Wards(WardID),
    CONSTRAINT FK_Listings_Users FOREIGN KEY (UserID) REFERENCES Users(UserID),
	CONSTRAINT FK_Listings_Categories FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);
GO

-- 7. Bảng ListingImages (Hình ảnh Tin đăng)
CREATE TABLE ListingImages (
    ImageID INT PRIMARY KEY IDENTITY(1,1),
    ListingID INT NOT NULL,
    ImagePath VARCHAR(500) NOT NULL,
    IsPrimary BIT NOT NULL DEFAULT 0, -- 1 nếu là ảnh chính, 0 nếu là ảnh phụ
    CONSTRAINT FK_ListingImages_Listings FOREIGN KEY (ListingID) REFERENCES Listings(ListingID) ON DELETE CASCADE
);
GO

-- 8. Bảng Amenities (Tiện ích)
CREATE TABLE Amenities (
    AmenityID INT PRIMARY KEY IDENTITY(1,1),
    AmenityName NVARCHAR(100) NOT NULL UNIQUE,
    IconClass VARCHAR(50) NULL -- Lớp CSS cho biểu tượng (ví dụ: 'fa-wifi')
);
GO

-- 9. Bảng ListingAmenities (Tin đăng - Tiện ích)
CREATE TABLE ListingAmenities (
    ListingID INT NOT NULL,
    AmenityID INT NOT NULL,
    PRIMARY KEY (ListingID, AmenityID), -- Khóa chính kép
    CONSTRAINT FK_ListingAmenities_Listings FOREIGN KEY (ListingID) REFERENCES Listings(ListingID) ON DELETE CASCADE,
    CONSTRAINT FK_ListingAmenities_Amenities FOREIGN KEY (AmenityID) REFERENCES Amenities(AmenityID) ON DELETE CASCADE
);
GO

-- 10. Bảng Reviews (Đánh giá)
CREATE TABLE Reviews (
    ReviewID INT PRIMARY KEY IDENTITY(1,1),
    Rating INT NOT NULL CHECK (Rating >= 1 AND Rating <= 5), -- Số sao đánh giá từ 1 đến 5
    Comment NVARCHAR(1000) NULL,
    UserID INT NOT NULL, -- Sinh viên đã viết đánh giá
    ListingID INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Reviews_Users FOREIGN KEY (UserID) REFERENCES Users(UserID),
    CONSTRAINT FK_Reviews_Listings FOREIGN KEY (ListingID) REFERENCES Listings(ListingID) ON DELETE CASCADE
);
GO

-- 11. Bảng RoommatePosts (Tin tìm bạn ở ghép)
CREATE TABLE RoommatePosts (
    PostID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL, -- Sinh viên đã đăng tin
    Title NVARCHAR(255) NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    GenderPreference NVARCHAR(20) NULL, -- 'Nam', 'Nữ', 'Không yêu cầu'
    DesiredArea NVARCHAR(100) NULL, -- Khu vực mong muốn (tên quận/phường)
    ContactInfo NVARCHAR(255) NOT NULL, -- Thông tin liên hệ công khai
    Status INT NOT NULL DEFAULT 0, -- 0: Chờ duyệt, 1: Đã duyệt, 2: Bị từ chối
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_RoommatePosts_Users FOREIGN KEY (UserID) REFERENCES Users(UserID)
);
GO

-- 12. Bảng BlogPosts (Bài viết Blog)
CREATE TABLE BlogPosts (
    PostID INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(255) NOT NULL,
    Excerpt NVARCHAR(1000) NULL, -- Đoạn tóm tắt ngắn
    Content NVARCHAR(MAX) NOT NULL, -- Nội dung đầy đủ của bài viết
    ImagePath VARCHAR(500) NULL, -- Ảnh đại diện của bài viết
    UserID INT NOT NULL, -- Tác giả bài viết (thường là Admin)
    Status INT NOT NULL DEFAULT 0, -- 0: Bản nháp, 1: Đã đăng
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    LastModified DATETIME2 NULL,
    CONSTRAINT FK_BlogPosts_Users FOREIGN KEY (UserID) REFERENCES Users(UserID)
);
GO
-- 13. Bảng RoommatePostComments
CREATE TABLE RoommatePostComments (
    CommentID INT PRIMARY KEY IDENTITY(1,1),
    Content NVARCHAR(1000) NOT NULL, -- Nội dung bình luận, không được trống
    PostID INT NOT NULL, -- Khóa ngoại đến tin tìm bạn ở ghép
    UserID INT NOT NULL, -- Khóa ngoại đến người dùng đã viết bình luận
    ParentCommentID INT NULL, -- Dùng để tạo bình luận trả lời (threaded comments)
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_RoommatePostComments_RoommatePosts FOREIGN KEY (PostID) REFERENCES RoommatePosts(PostID) ON DELETE CASCADE,
    CONSTRAINT FK_RoommatePostComments_Users FOREIGN KEY (UserID) REFERENCES Users(UserID),
    CONSTRAINT FK_RoommatePostComments_ParentComment FOREIGN KEY (ParentCommentID) REFERENCES RoommatePostComments(CommentID)
);
GO

-- Tạo Index trên các cột thường xuyên được truy vấn để cải thiện hiệu suất
CREATE INDEX IX_Listings_WardID ON Listings (WardID);
CREATE INDEX IX_Listings_UserID ON Listings (UserID);
CREATE INDEX IX_Listings_Status ON Listings (Status);
CREATE INDEX IX_Listings_CategoryID ON Listings (CategoryID);
CREATE INDEX IX_Reviews_ListingID ON Reviews (ListingID);
CREATE INDEX IX_Reviews_UserID ON Reviews (UserID);
CREATE INDEX IX_RoommatePosts_UserID ON RoommatePosts (UserID);
CREATE INDEX IX_RoommatePostComments_PostID ON RoommatePostComments (PostID);
CREATE INDEX IX_RoommatePostComments_UserID ON RoommatePostComments (UserID);
CREATE INDEX IX_Users_Email ON Users (Email);
CREATE INDEX IX_BlogPosts_UserID ON BlogPosts (UserID);

INSERT INTO Roles (RoleName) VALUES
('Admin'),
('Landlord'),
('Student');
GO

INSERT INTO Users (FullName, Email, PasswordHash, PhoneNumber, AvatarPath, RoleID, IsActive, CreatedAt)
VALUES
(N'Nguyễn Văn Tư', 'admin@hsvhousing.com', '$2a$11$L9iHlP00pS5if7OjngTree4TvywTiCNmIO83egi3EOtD3fNQDtBMi', '0905123456', '~/Content/assets/img/admin.png', 1, 1, GETDATE()),
(N'Lê Ngọc Ẩn', 'ngocan@hsvhousing.com', '$2a$11$L9iHlP00pS5if7OjngTree4TvywTiCNmIO83egi3EOtD3fNQDtBMi', '0814277377', '~/Content/assets/img/landlord-1.png', 2, 1, GETDATE()),
(N'Đinh Xuân Cường', 'xuancuong@hsvhousing.com', '$2a$11$L9iHlP00pS5if7OjngTree4TvywTiCNmIO83egi3EOtD3fNQDtBMi', '0915519357', '~/Content/assets/img/landlord-2.png', 2, 1, GETDATE()),
(N'Đào Ngọc Duy Chính', 'duychinh@hsvhousing.com', '$2a$11$L9iHlP00pS5if7OjngTree4TvywTiCNmIO83egi3EOtD3fNQDtBMi', '0383641042', '~/Content/assets/img/landlord-3.png', 2, 1, GETDATE()),
(N'Hoàng Văn Giáp', 'vangiap@hsvhousing.com', '$2a$11$L9iHlP00pS5if7OjngTree4TvywTiCNmIO83egi3EOtD3fNQDtBMi', '0937492007', '~/Content/assets/img/student-1.png', 3, 1, GETDATE()),
(N'Phan Quang Nam', 'quangnam@hsvhousing.com', '$2a$11$L9iHlP00pS5if7OjngTree4TvywTiCNmIO83egi3EOtD3fNQDtBMi', '0937877182', '~/Content/assets/img/student-2.png', 3, 1, GETDATE()),
(N'Nguyễn Văn Thành', 'vanthanh@hsvhousing.com', '$2a$11$L9iHlP00pS5if7OjngTree4TvywTiCNmIO83egi3EOtD3fNQDtBMi', '0919843787', '~/Content/assets/img/student-3.png', 3, 1, GETDATE()),
(N'Phạm Hàn Thức', 'hanthuc@hsvhousing.com', '$2a$11$L9iHlP00pS5if7OjngTree4TvywTiCNmIO83egi3EOtD3fNQDtBMi', '0981533476', '~/Content/assets/img/student-4.png', 3, 1, GETDATE()),
(N'Nguyễn Văn Hai', 'vanhai@hsvhousing.com', '$2a$11$L9iHlP00pS5if7OjngTree4TvywTiCNmIO83egi3EOtD3fNQDtBMi', '0905656536', '~/Content/assets/img/student-5.png', 3, 1, GETDATE()),
(N'Lê Thành Được', 'thanhduoc@hsvhousing.com', '$2a$11$L9iHlP00pS5if7OjngTree4TvywTiCNmIO83egi3EOtD3fNQDtBMi', '0901880768', '~/Content/assets/img/student-6.png', 3, 1, GETDATE()),
(N'Nguyễn Văn Dũng', 'vandung@hsvhousing.com', '$2a$11$L9iHlP00pS5if7OjngTree4TvywTiCNmIO83egi3EOtD3fNQDtBMi', '0916312456', '~/Content/assets/img/student-7.png', 3, 1, GETDATE()),
(N'user demo', 'userdemo@hsvhousing.com', '$2a$11$L9iHlP00pS5if7OjngTree4TvywTiCNmIO83egi3EOtD3fNQDtBMi', '0936927300', '~/Content/assets/img/student-8.png', 3, 1, GETDATE());
GO

INSERT INTO Categories (CategoryName, IconPath) VALUES
(N'Nhà trọ & Phòng trọ', '~/Content/assets/img/icon-nha-tro.png'),
(N'Nhà nguyên căn', '~/Content/assets/img/icon-nha-nguyen-can.png'),
(N'Chung cư mini', '~/Content/assets/img/icon-chung-cu-mini.png'),
(N'Ký túc xá', '~/Content/assets/img/icon-ky-tuc-xa.png'),
(N'Nhà tập thể', '~/Content/assets/img/icon-nha-tap-the.png'),
(N'Tìm người ở ghép', '~/Content/assets/img/icon-tim-nguoi-o-ghep.png');
GO

INSERT INTO Amenities (AmenityName, IconClass) VALUES
(N'Wifi Miễn phí', 'fa-wifi'),
(N'Bãi đậu xe', 'fa-motorcycle'),
(N'Ban công', 'fa-wind'),
(N'Điều hòa', 'fa-snowflake'),
(N'Camera an ninh','fa-camera'),
(N'Sân phơi quần áo', 'fa-map-signs');
GO

-- Thêm các Quận/Huyện của Hà Nội
INSERT INTO Districts (DistrictName) VALUES
(N'Quận Ba Đình'),
(N'Quận Hoàn Kiếm'),
(N'Quận Hai Bà Trưng'),
(N'Quận Đống Đa'),
(N'Quận Tây Hồ'),
(N'Quận Cầu Giấy'),
(N'Quận Thanh Xuân'),
(N'Quận Hoàng Mai'),
(N'Quận Long Biên'),
(N'Quận Hà Đông');
GO

-- Thêm các Phường/Xã tương ứng
-- Quận Ba Đình
INSERT INTO Wards (WardName, DistrictID) VALUES
(N'Phường Cống Vị', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Ba Đình')),
(N'Phường Điện Biên', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Ba Đình')),
(N'Phường Đội Cấn', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Ba Đình')),
(N'Phường Giảng Võ', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Ba Đình')),
(N'Phường Kim Mã', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Ba Đình')),
(N'Phường Liễu Giai', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Ba Đình')),
(N'Phường Ngọc Hà', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Ba Đình')),
(N'Phường Ngọc Khánh', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Ba Đình')),
(N'Phường Nguyễn Trung Trực', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Ba Đình')),
(N'Phường Phúc Xá', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Ba Đình')),
(N'Phường Quán Thánh', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Ba Đình')),
(N'Phường Thành Công', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Ba Đình')),
(N'Phường Trúc Bạch', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Ba Đình')),
(N'Phường Vĩnh Phúc', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Ba Đình'));
GO
-- Quận Hoàn Kiếm
INSERT INTO Wards (WardName, DistrictID) VALUES
(N'Phường Chương Dương', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Cửa Đông', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Cửa Nam', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Đồng Xuân', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Hàng Bạc', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Hàng Bài', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Hàng Bồ', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Hàng Bông', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Hàng Buồm', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Hàng Đào', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Hàng Gai', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Hàng Mã', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Hàng Trống', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Lý Thái Tổ', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Phan Chu Trinh', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Phúc Tân', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Trần Hưng Đạo', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm')),
(N'Phường Tràng Tiền', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàn Kiếm'));
GO
-- Quận Hai Bà Trưng
INSERT INTO Wards (WardName, DistrictID) VALUES
(N'Phường Bách Khoa', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hai Bà Trưng')),
(N'Phường Bạch Mai', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hai Bà Trưng')),
(N'Phường Lê Đại Hành', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hai Bà Trưng')),
(N'Phường Minh Khai', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hai Bà Trưng')),
(N'Phường Phố Huế', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hai Bà Trưng')),
(N'Phường Quỳnh Mai', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hai Bà Trưng')),
(N'Phường Vĩnh Tuy', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hai Bà Trưng'));
GO
-- Quận Đống Đa
INSERT INTO Wards (WardName, DistrictID) VALUES
(N'Phường Cát Linh', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Đống Đa')),
(N'Phường Hàng Bột', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Đống Đa')),
(N'Phường Láng Hạ', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Đống Đa')),
(N'Phường Láng Thượng', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Đống Đa')),
(N'Phường Nam Đồng', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Đống Đa')),
(N'Phường Ô Chợ Dừa', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Đống Đa')),
(N'Phường Quang Trung', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Đống Đa')),
(N'Phường Quốc Tử Giám', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Đống Đa')),
(N'Phường Thịnh Quang', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Đống Đa')),
(N'Phường Trung Liệt', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Đống Đa')),
(N'Phường Văn Miếu', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Đống Đa'));
GO
-- Quận Tây Hồ
INSERT INTO Wards (WardName, DistrictID) VALUES
(N'Phường Bưởi', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Tây Hồ')),
(N'Phường Nhật Tân', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Tây Hồ')),
(N'Phường Phú Thượng', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Tây Hồ')),
(N'Phường Quảng An', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Tây Hồ')),
(N'Phường Thụy Khuê', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Tây Hồ')),
(N'Phường Tứ Liên', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Tây Hồ')),
(N'Phường Xuân La', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Tây Hồ')),
(N'Phường Yên Phụ', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Tây Hồ'));
GO
-- Quận Cầu Giấy
INSERT INTO Wards (WardName, DistrictID) VALUES
(N'Phường Dịch Vọng', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Cầu Giấy')),
(N'Phường Dịch Vọng Hậu', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Cầu Giấy')),
(N'Phường Mai Dịch', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Cầu Giấy')),
(N'Phường Nghĩa Đô', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Cầu Giấy')),
(N'Phường Nghĩa Tân', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Cầu Giấy')),
(N'Phường Quan Hoa', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Cầu Giấy')),
(N'Phường Trung Hòa', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Cầu Giấy')),
(N'Phường Yên Hòa', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Cầu Giấy'));
GO
-- Quận Thanh Xuân
INSERT INTO Wards (WardName, DistrictID) VALUES
(N'Phường Hạ Đình', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Thanh Xuân')),
(N'Phường Khương Đình', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Thanh Xuân')),
(N'Phường Khương Mai', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Thanh Xuân')),
(N'Phường Khương Trung', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Thanh Xuân')),
(N'Phường Kim Giang', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Thanh Xuân')),
(N'Phường Nhân Chính', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Thanh Xuân')),
(N'Phường Phương Liệt', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Thanh Xuân')),
(N'Phường Thanh Xuân Bắc', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Thanh Xuân')),
(N'Phường Thanh Xuân Nam', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Thanh Xuân')),
(N'Phường Thanh Xuân Trung', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Thanh Xuân')),
(N'Phường Thượng Đình', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Thanh Xuân'));
GO
-- Quận Hoàng Mai
INSERT INTO Wards (WardName, DistrictID) VALUES
(N'Phường Đại Kim', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàng Mai')),
(N'Phường Định Công', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàng Mai')),
(N'Phường Giáp Bát', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàng Mai')),
(N'Phường Hoàng Liệt', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàng Mai')),
(N'Phường Hoàng Văn Thụ', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàng Mai')),
(N'Phường Lĩnh Nam', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàng Mai')),
(N'Phường Mai Động', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàng Mai')),
(N'Phường Tân Mai', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàng Mai')),
(N'Phường Thanh Trì', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàng Mai')),
(N'Phường Thịnh Liệt', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàng Mai')),
(N'Phường Trần Phú', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàng Mai')),
(N'Phường Tương Mai', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàng Mai')),
(N'Phường Vĩnh Hưng', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàng Mai')),
(N'Phường Yên Sở', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hoàng Mai'));
GO
-- Quận Long Biên
INSERT INTO Wards (WardName, DistrictID) VALUES
(N'Phường Bồ Đề', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Long Biên')),
(N'Phường Cự Khối', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Long Biên')),
(N'Phường Đức Giang', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Long Biên')),
(N'Phường Gia Thụy', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Long Biên')),
(N'Phường Giang Biên', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Long Biên')),
(N'Phường Long Biên', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Long Biên')),
(N'Phường Ngọc Lâm', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Long Biên')),
(N'Phường Ngọc Thụy', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Long Biên')),
(N'Phường Phúc Đồng', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Long Biên')),
(N'Phường Phúc Lợi', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Long Biên')),
(N'Phường Sài Đồng', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Long Biên')),
(N'Phường Thạch Bàn', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Long Biên')),
(N'Phường Thượng Thanh', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Long Biên')),
(N'Phường Việt Hưng', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Long Biên'));
GO
-- Quận Hà Đông
INSERT INTO Wards (WardName, DistrictID) VALUES
(N'Phường Biên Giang', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông')),
(N'Phường Đồng Mai', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông')),
(N'Phường Hà Cầu', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông')),
(N'Phường Kiến Hưng', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông')),
(N'Phường Mộ Lao', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông')),
(N'Phường Nguyễn Trãi', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông')),
(N'Phường Phú La', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông')),
(N'Phường Phú Lãm', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông')),
(N'Phường Phú Lương', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông')),
(N'Phường Phúc La', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông')),
(N'Phường Quang Trung', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông')),
(N'Phường Vạn Phúc', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông')),
(N'Phường Văn Quán', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông')),
(N'Phường Yên Nghĩa', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông')),
(N'Phường Yết Kiêu', (SELECT DistrictID FROM Districts WHERE DistrictName = N'Quận Hà Đông'));
GO

INSERT INTO Listings (Title, Description, Price, Area, MaxOccupancy, AddressStreet, WardID, CategoryID, Status, UserID, CreatedAt) VALUES
(N'NGÕ 190 ĐƯỜNG NGUYỄN TRÃI', N'Phòng trọ mới xây, đầy đủ tiện nghi cơ bản, an ninh tốt...', 4800000, 20, 3, N'Ngõ 190 Nguyễn Trãi', (SELECT WardID FROM Wards WHERE WardName = N'Phường Thượng Đình'), (SELECT CategoryID FROM Categories WHERE CategoryName = N'Nhà trọ & Phòng trọ'), 1, 2, '2025-09-26 10:00:00'),
(N'NHÀ TRỌ TRÊN ĐƯỜNG GIẢI PHÓNG', N'Nhà nguyên căn 3 tầng, phù hợp cho nhóm sinh viên 4-5 người...', 4200000, 45, 3, N'Ngõ số 1, Bùi Xương Trạch', (SELECT WardID FROM Wards WHERE WardName = N'Phường Khương Đình'), (SELECT CategoryID FROM Categories WHERE CategoryName = N'Nhà nguyên căn'), 1, 3, '2025-09-25 14:30:00'),
(N'PANDA HOME', N'Mô hình ký túc xá cao cấp, giường tầng hiện đại, có rèm che riêng tư...', 3500000, 18, 2, N'Số 47, Ngõ 255, phố Vọng', (SELECT WardID FROM Wards WHERE WardName = N'Phường Bách Khoa'), (SELECT CategoryID FROM Categories WHERE CategoryName = N'Ký túc xá'), 1, 3, '2025-09-24 08:00:00'),
(N'PHÒNG TRỌ MỚI XÂY DỊCH VỌNG HẬU - CẦU GIẤY', N'Phòng trọ mới xây 100%, nội thất cao cấp, cửa sổ thoáng mát. Khu vực an ninh tốt, gần ĐH Quốc Gia, thuận tiện đi lại. Có chỗ để xe rộng rãi.', 3500000, 18, 2,  N'Số 12, Ngõ 123, đường Dịch Vọng Hậu', (SELECT WardID FROM Wards WHERE WardName = N'Phường Dịch Vọng Hậu'), (SELECT CategoryID FROM Categories WHERE CategoryName = N'Nhà trọ & Phòng trọ'), 1, 4, '2025-09-23 09:15:00'),
(N'CHUNG CƯ MINI 25M² - NGUYỄN TRÃI, THANH XUÂN', N'Chung cư mini full nội thất: điều hòa, nóng lạnh, tủ lạnh, máy giặt. View thoáng, ban công rộng. Thang máy, bảo vệ 24/24.', 5200000, 25, 2, N'Số 25, ngõ 234 đường Nguyễn Trãi', (SELECT WardID FROM Wards WHERE WardName = N'Phường Thanh Xuân Trung'), (SELECT CategoryID FROM Categories WHERE CategoryName = N'Chung cư mini'), 1, 3, '2025-09-22 16:45:00'),
(N'Nhà TẬP THỂ CỔ ĐIỂN - Ô CHỢ DỪA, ĐỐNG ĐA', N'Nhà tập thể cũ nhưng sạch sẽ, tiện nghi đầy đủ. Phù hợp sinh viên tiết kiệm. Gần các trường ĐH Bách Khoa, Xây Dựng, Kinh tế Quốc dân.', 2800000, 15, 2, N'Số 8, tập thể Ô Chợ Dừa', (SELECT WardID FROM Wards WHERE WardName = N'Phường Ô Chợ Dừa'), (SELECT CategoryID FROM Categories WHERE CategoryName = N'Nhà tập thể'), 1, 2, '2025-09-21 11:20:00'),
(N'KÝ TÚC XÁ CAO CẤP STAR HOME - BẠCH MAI', N'Ký túc xá tiêu chuẩn 4 sao: giường tầng có rèm riêng tư, tủ đồ cá nhân, điều hòa. Dịch vụ dọn phòng hàng tuần. Camera an ninh toàn khu.', 3200000, 20, 4, N'Số 56, ngõ 78 phố Bạch Mai', (SELECT WardID FROM Wards WHERE WardName = N'Phường Bạch Mai'), (SELECT CategoryID FROM Categories WHERE CategoryName = N'Ký túc xá'), 1, 3, '2025-09-20 14:30:00'),
(N'Nhà NGUYÊN CĂN 3 TẦNG - VĂN QUÁN, HÀ ĐÔNG', N'Nhà nguyên căn 3 tầng, 4 phòng ngủ, 2 wc. Sân phơi rộng, thoáng mát. Phù hợp nhóm sinh viên 4-5 người. Có chỗ nấu ăn riêng.', 7500000, 65, 5, N'Số 45, đường Văn Quán', (SELECT WardID FROM Wards WHERE WardName = N'Phường Văn Quán'), (SELECT CategoryID FROM Categories WHERE CategoryName = N'Nhà nguyên căn'), 1, 2, '2025-09-19 10:00:00'),
(N'PHÒNG TRỌ VIEW HỒ TÂY - YÊN PHỤ, TÂY HỒ', N'Phòng trọ view hồ Tây tuyệt đẹp, ban công rộng. Nội thất mới 100%, thiết kế hiện đại. Khu vực yên tĩnh, mát mẻ quanh năm.', 4800000, 22, 2, N'Số 12, đường Yên Phụ', (SELECT WardID FROM Wards WHERE WardName = N'Phường Yên Phụ'), (SELECT CategoryID FROM Categories WHERE CategoryName = N'Nhà trọ & Phòng trọ'), 1, 4, '2025-09-18 13:15:00');
GO

INSERT INTO ListingImages (ListingID, ImagePath, IsPrimary) VALUES
(1, '~/Content/assets/img/listing-1.jpg', 1),
(2, '~/Content/assets/img/listing-2.jpg', 1),
(3, '~/Content/assets/img/listing-3.jpg', 1),
(4, '~/Content/assets/img/listing-4.jpg', 1),
(4, '~/Content/assets/img/listing-4-2.jpg', 0),
(5, '~/Content/assets/img/listing-5.jpg', 1),
(5, '~/Content/assets/img/listing-5-2.jpg', 0),
(6, '~/Content/assets/img/listing-6.jpg', 1),
(7, '~/Content/assets/img/listing-7.jpg', 1),
(7, '~/Content/assets/img/listing-7-2.jpg', 0),
(8, '~/Content/assets/img/listing-8.jpg', 1),
(8, '~/Content/assets/img/listing-8-2.jpg', 0),
(9, '~/Content/assets/img/listing-9.jpg', 1),
(9, '~/Content/assets/img/listing-9-2.jpg', 0);
GO

 INSERT INTO ListingAmenities (ListingID, AmenityID) VALUES
(1, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Wifi Miễn phí')),
(1, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Bãi đậu xe')),
(2, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Wifi Miễn phí')),
(2, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Ban công')),
(3, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Wifi Miễn phí')),
(3, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Điều hòa')),
(4, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Wifi Miễn phí')),
(4, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Bãi đậu xe')),
(5, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Wifi Miễn phí')),
(5, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Điều hòa')),
(5, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Ban công')),
(6, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Wifi Miễn phí')),
(7, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Wifi Miễn phí')),
(7, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Điều hòa')),
(7, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Bãi đậu xe')),
(8, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Wifi Miễn phí')),
(8, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Ban công')),
(9, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Wifi Miễn phí')),
(9, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Điều hòa')),
(9, (SELECT AmenityID FROM Amenities WHERE AmenityName = N'Ban công'));
GO

INSERT INTO Reviews (Rating, Comment, UserID, ListingID) VALUES
(5, N'Phòng rất sạch sẽ, an ninh tốt.', 5, 1),
(4, N'Giá cả hợp lý, gần trường.', 6, 1),
(5, N'Nhà rộng rãi, thoáng mát, phù hợp ở nhóm.', 7, 2),
(5, N'Phòng mới và sạch sẽ, chủ nhà nhiệt tình. Rất hài lòng!', 8, 4),
(4, N'Vị trí thuận tiện, gần trường. Giá cả hợp lý.', 9, 4),
(5, N'Chung cư mini đẹp, đầy đủ tiện nghi. View rất tốt!', 10, 5),
(4, N'Phòng ấm áp vào mùa đông, mát vào mùa hè. Đáng đồng tiền.', 11, 5),
(3, N'Nhà cũ nhưng sạch sẽ, giá rẻ phù hợp sinh viên.', 5, 6),
(5, N'Ký túc xá sạch sẽ, an ninh tốt. Dịch vụ tuyệt vời!', 6, 7),
(4, N'Phù hợp cho sinh viên, nhiều tiện ích xung quanh.', 12, 7),
(5, N'Nhà rộng rãi, thoáng mát. Nhóm 5 người ở rất thoải mái.', 8, 8),
(5, N'View hồ Tây quá tuyệt! Phòng đẹp, sạch sẽ.', 10, 9),
(4, N'Giá hơi cao nhưng xứng đáng với view và tiện nghi.', 7, 9);
GO

INSERT INTO BlogPosts (Title, Excerpt, Content, ImagePath, UserID, Status, CreatedAt)
VALUES
(
    N'Kinh nghiệm thuê phòng trọ an toàn và hiệu quả',
    N'Tìm hiểu những mẹo hữu ích để có thể tìm được phòng trọ ưng ý với giá cả phải chăng mà vẫn đảm bảo an toàn.',
    N'Trước khi bạn đi tìm trọ phải xác định các tiêu chí phòng trọ mà bạn muốn tìm và mức giá mà có thể bỏ ra để thuê trọ. 
	Các tiêu chí bạn đặt ra cần phải rõ ràng và hợp lý. Dưới đây là một số gợi ý cho bạn:
	<h4>1. Xác định khu vực thuê trọ </h4>
	Khi tìm phòng trọ nên xác định khu vực bạn định thuê trọ. Đầu tiên hãy ưu tiên những vị trí thuận tiện cho việc học tập, làm việc của bạn nhất. 
	Nhà trọ gần nơi học, nơi làm sẽ giúp bạn tiết kiệm thời gian di chuyển cũng như tiền xăng xe. 
	Xét về lâu dài sẽ có lợi hơn so với thuê nhà giá rẻ mà khoảng cách quá xa.
	Cũng cần lưu ý xem các tuyến đường di chuyển có dễ lưu thông không hay luôn trong trạng thái kẹt xe. 
	Chắc chắn bạn không muốn mỗi ngày phải mất hàng giờ nhích từng chút một trong dòng người kẹt xe và hít đầy khói bụi, đúng không?
	Tiếp đến bạn nên chọn khu vực đông dân cư, gần chợ và bệnh viện thì càng tốt. 
	Bên cạnh đó cũng hãy quan tâm tìm hiểu xem khu vực này có thường bị ngập khi trời mưa không.
	Ngoài ra không nên tìm nhà trọ nơi quá hẻo lánh và không có tính an ninh cao.
	<h4>2. Các loại phí khi thuê nhà trọ, phòng trọ</h4>
	Giá cả là yếu tố quan trọng ảnh hưởng tới quyết định thuê nhà trọ – phòng trọ của bạn. Thị trường giá cả phòng trọ hiện nay rất đa dạng, tùy vào kích thước, không gian nhà trọ mà có những mức giá tương đương. 
	Những phòng trọ đầy đủ tiện nghi và rộng rãi thì thường đòi hỏi mức giá cao hơn so các phòng nhỏ hẹp.
	Tầm giá thuê phòng trọ bình dân hiện nay thường trong khoảng 1.000.000đ – 4.000.000đ, tùy diện tích, tiện nghi và vị trí.
	Bên cạnh giá cả phòng thuê bạn cũng cần chú ý đến giá tiền điện, tiền nước, phí gửi xe, tiền wifi, vệ sinh, … 
	Mọi thứ cần thật rõ ràng với chủ trọ ngay từ đầu, tránh những tranh chấp về sau. 
	Có nhiều trường hợp chủ trọ báo giá thuê nhà rất rẻ, nhưng khi tới ở thì mới tá hỏa có nhiều chi phí phát sinh với giá “sốc”.
	Khi thuê phòng trọ thường thì bạn cần đặt cọc tiền. Thông thường sẽ bằng 1 – 2 tháng tiền trọ, nhưng tốt nhất chỉ nên là 1 tháng. 
	Hãy cảnh giác với những nơi hối thúc bạn đặt tiền cọc khi chưa ký hợp đồng, hoặc đòi hỏi số tiền cọc quá lớn.
	Đọc kỹ hợp đồng trước khi ký.',
    '~/Content/assets/img/blog-1.jpg',
    1, 1,'2023-10-24 10:00:00'
),
(
    N'10 cách tiết kiệm chi phí sinh hoạt khi ở trọ',
    N'Để giảm bớt gánh nặng tài chính, sinh viên có thể áp dụng các mẹo nhỏ trong chi tiêu hàng ngày khi ở trọ.',
    N'<h4>1. Lựa chọn khu vực thuê trọ</h4> Mức giá thuê trọ ở ngoại thành thường thấp hơn so với các khu vực trung tâm. Điều này giúp sinh viên tiết kiệm một khoản tiền lớn mỗi tháng.
	<h4>2. Tự nấu ăn</h4> Thay vì thường xuyên ăn ngoài, việc nấu ăn tại nhà không chỉ giúp bạn tiết kiệm một khoản chi phí đáng kể mà còn mang lại nhiều lợi ích khác về sức khỏe và dinh dưỡng.
	<h4>3. Sử dụng các thiết bị tiết kiệm điện</h4> Hãy nhớ tắt đèn và các thiết bị điện không sử dụng để tiết kiệm chi phí điện năng hàng tháng. Một thói quen tuy đơn giản nhưng lại vô cùng hiệu quả. 
	Bên cạnh việc tắt đèn khi ra khỏi phòng hoặc khi không cần thiết bạn cũng nên kiểm tra và ngắt nguồn những thiết bị điện như máy tính, tivi hay đồ dùng điện khác khi không sử dụng, vì nhiều thiết bị vẫn tiêu tốn điện năng trong chế độ chờ.
	<h4>4. Sống cùng bạn bè</h4> Chia sẻ phòng với bạn bè không chỉ giúp bạn giảm thiểu đáng kể chi phí thuê trọ mỗi tháng, mà còn mang lại nhiều lợi ích khác về tài chính. 
	Khi sống chung, bạn không chỉ tiết kiệm được tiền thuê mà còn có cơ hội chia sẻ các chi phí sinh hoạt hàng ngày bao gồm hóa đơn điện, nước, Internet và các dịch vụ khác',
    '~/Content/assets/img/blog-2.png',
    1,1,'2023-10-20 11:30:00'
),
(
    N'Những điều cần lưu ý khi ký hợp đồng thuê nhà',
    N'Đảm bảo quyền lợi của mình bằng cách nắm rõ các điều khoản quan trọng trong hợp đồng thuê nhà.',
    N'<h4>1. Đối tượng của hợp đồng</h4>
	Nên kiểm tra kỹ thông tin của căn nhà cho thuê được nêu trong hợp đồng đã đúng với căn nhà trong sổ đỏ và thực tế chưa, thời hạn thuê như thế nào. 
	Đặc biệt, các bạn nên lưu ý thêm về thời điểm bàn giao căn nhà và hiện trạng bàn giao như thế nào. Những vấn đề này cần được thể hiện rõ trong hợp đồng để đảm bảo quyền lợi của các bên.
	<h4>2. Giá cả và phương thức thanh toán</h4>
	Cần kiểm tra kỹ giá thuê trong hợp đồng đã đúng với thỏa thuận giữa hai bên chưa, giá này đã bao gồm các khoản thuế, phí hay không.
	Ngoài ra, bạn cũng cần kiểm tra phương thức thanh toán như thế nào để đảm bảo rõ ràng trong quá trình thực hiện.
	<h4>3. Trách nhiệm của hai bên</h4>
	<h4>4. Thời hạn cho thuê</h4>
	Thường thì người thuê nhà có quan niệm khá đơn giản về thời hạn của hợp đồng thuê nhà, họ thường quen với khái niệm phổ biến là thuê nhà 3 tháng, 6 tháng, 1 năm, 3 năm,… Tuy nhiên, nội dung này cũng cần có sự quan tâm, thỏa thuận và làm rõ giữa giữa các bên trước khi ký hợp đồng, cụ thể như: thời hạn thuê nhà tính theo năm hay tháng? Ngày bắt đầu được tính từ ngày nào? Có được gia hạn thời gian thuê nhà hay không? Số lần gia hạn? 
	Khoảng thời gian gia hạn hợp đồng? Có thể đơn phương chấm dứt hợp đồng trước thời hạn hay không?',
    '~/Content/assets/img/blog-3.png',
    1, 1, '2023-10-15 15:00:00'
);
GO

INSERT INTO RoommatePosts (UserID, Title, Content, GenderPreference, DesiredArea, ContactInfo, Status, CreatedAt) VALUES
    (6, N'Tìm bạn ở ghép khu vực Cầu Giấy', 
     N'Mình là sinh viên năm 2 ĐH Quốc Gia, cần tìm 1 bạn ở ghép phòng trọ tại Cầu Giấy. 
	 Yêu cầu: sạch sẽ, thích nấu ăn.',
     N'Nữ', N'Cầu Giấy', N'0937877182 - kimthoa@hsvhousing.com', 1, '2025-09-25 10:00:00'),
    
    (11, N'Tìm bạn nam ở ghép khu vực Thanh Xuân', 
     N'Sinh viên CNTT, cần tìm bạn nam ở ghép phòng tại Thanh Xuân. Ưu tiên bạn cùng trường hoặc cùng ngành học.',
     N'Nam', N'Thanh Xuân', N'0916312456', 1, '2025-09-24 14:30:00'),
    
    (12, N'Tìm bạn ở ghép không phân biệt giới tính', 
     N'Mình dễ tính, cần tìm bạn ở ghép khu vực Hai Bà Trưng. Có thể share phòng lớn hoặc thuê nguyên căn.',
     N'Không yêu cầu', N'Hai Bà Trưng', N'0936927300 - thienqui@hsvhousing.com', 1, '2025-09-23 16:45:00');
GO

INSERT INTO RoommatePostComments (Content, PostID, UserID, ParentCommentID) VALUES
(N'Bạn ơi, phòng giá bao nhiêu một tháng thế?', 2, 5, Null),
(N'Mình cũng đang tìm phòng khu Cầu Giấy nè, bạn tìm được người chưa?', 1, 8, Null),
(N'Phòng mình đang thuê là 3tr/tháng nhé, chia đôi mỗi người 1.5tr đó bạn.', 2, 11, 1),
(N'Oke bạn, để mình suy nghĩ thêm nhé.', 2, 5, 1);
GO