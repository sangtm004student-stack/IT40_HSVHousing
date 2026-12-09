using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HSVHousing.Models;
using HSVHousing.Controllers;

namespace HSVHousing.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserManagementController : BaseController
    {
        private HSVHousingDBEntities db = new HSVHousingDBEntities();

        // GET: Admin/UserManagement
        public ActionResult Index()
        {
            return View();
        }

        // GET: Admin/UserManagement/GetUsers
        [HttpGet]
        public JsonResult GetUsers(int? roleId, bool? isActive, string search = "", int page = 1, int pageSize = 10)
        {
            try
            {
                var query = db.Users.Include("Role").AsQueryable();

                if (roleId.HasValue)
                {
                    query = query.Where(u => u.RoleID == roleId.Value);
                }

                if (isActive.HasValue)
                {
                    query = query.Where(u => u.IsActive == isActive.Value);
                }

                if (!string.IsNullOrWhiteSpace(search))
                {
                    string kw = search.Trim().ToLower();
                    query = query.Where(u => u.FullName.ToLower().Contains(kw)
                        || u.Email.ToLower().Contains(kw)
                        || (u.PhoneNumber != null && u.PhoneNumber.Contains(kw)));
                }

                int totalUsers = query.Count();
                int totalPages = (int)Math.Ceiling((double)totalUsers / pageSize);
                int skip = (page - 1) * pageSize;

                var rawUsers = query
                    .OrderByDescending(u => u.CreatedAt)
                    .Skip(skip)
                    .Take(pageSize)
                    .Select(u => new
                    {
                        u.UserID,
                        u.FullName,
                        u.Email,
                        u.PhoneNumber,
                        u.AvatarPath,
                        u.RoleID,
                        RoleName = u.Role.RoleName,
                        u.IsActive,
                        u.CreatedAt,
                        u.LastLogin
                    })
                    .ToList();

                var users = rawUsers.Select(u => new
                {
                    u.UserID,
                    u.FullName,
                    u.Email,
                    u.PhoneNumber,
                    AvatarPath = !string.IsNullOrEmpty(u.AvatarPath) ? Url.Content(u.AvatarPath) : null,
                    u.RoleID,
                    u.RoleName,
                    u.IsActive,
                    CreatedAt = u.CreatedAt.ToString("dd/MM/yyyy"),
                    LastLogin = u.LastLogin.HasValue ? u.LastLogin.Value.ToString("dd/MM/yyyy HH:mm") : "-"
                }).ToList();

                var allTotal = db.Users.Count();
                var bannedCount = db.Users.Count(u => !u.IsActive);
                var stats = new
                {
                    total = allTotal,
                    active = allTotal - bannedCount,
                    banned = bannedCount,
                    admins = db.Users.Count(u => u.RoleID == 1)
                };

                return Json(new
                {
                    users = users,
                    totalPages = totalPages,
                    currentPage = page,
                    stats = stats
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: Admin/UserManagement/CreateUser
        [HttpPost]
        public JsonResult CreateUser(string fullName, string email, string phoneNumber, string password, int roleId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    return Json(new { success = false, message = "Vui lòng nhập đầy đủ họ tên, email và mật khẩu." });
                }

                if (password.Length < 6)
                {
                    return Json(new { success = false, message = "Mật khẩu phải có ít nhất 6 ký tự." });
                }

                if (db.Users.Any(u => u.Email == email.Trim()))
                {
                    return Json(new { success = false, message = "Email này đã được sử dụng." });
                }

                if (!db.Roles.Any(r => r.RoleID == roleId))
                {
                    return Json(new { success = false, message = "Vai trò không hợp lệ." });
                }

                var user = new User
                {
                    FullName = fullName.Trim(),
                    Email = email.Trim(),
                    PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim(),
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                    RoleID = roleId,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                db.Users.Add(user);
                db.SaveChanges();

                return Json(new { success = true, message = "Thêm người dùng thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Admin/UserManagement/BanUser
        [HttpPost]
        public JsonResult BanUser(int userId)
        {
            try
            {
                if (Session["UserID"] != null && Convert.ToInt32(Session["UserID"]) == userId)
                    return Json(new { success = false, message = "Không thể khóa chính tài khoản đang đăng nhập." });

                var user = db.Users.Find(userId);
                if (user == null)
                    return Json(new { success = false, message = "Không tìm thấy người dùng." });

                user.IsActive = false;
                db.SaveChanges();

                return Json(new { success = true, message = "Đã khóa tài khoản thành công." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Admin/UserManagement/UnbanUser
        [HttpPost]
        public JsonResult UnbanUser(int userId)
        {
            try
            {
                var user = db.Users.Find(userId);
                if (user == null)
                    return Json(new { success = false, message = "Không tìm thấy người dùng." });

                user.IsActive = true;
                db.SaveChanges();

                return Json(new { success = true, message = "Đã mở khóa tài khoản thành công." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Admin/UserManagement/DeleteUser
        [HttpPost]
        public JsonResult DeleteUser(int userId)
        {
            try
            {
                if (Session["UserID"] != null && Convert.ToInt32(Session["UserID"]) == userId)
                    return Json(new { success = false, message = "Không thể xóa chính tài khoản đang đăng nhập." });

                var user = db.Users.Find(userId);
                if (user == null)
                    return Json(new { success = false, message = "Không tìm thấy người dùng." });

                bool hasRelatedData = db.Listings.Any(l => l.UserID == userId)
                    || db.RoommatePosts.Any(rp => rp.UserID == userId)
                    || db.BlogPosts.Any(bp => bp.UserID == userId)
                    || db.Reviews.Any(r => r.UserID == userId)
                    || db.RoommatePostComments.Any(c => c.UserID == userId);

                if (hasRelatedData)
                {
                    return Json(new { success = false, message = "Người dùng này đã có dữ liệu (tin đăng, bài viết, đánh giá hoặc bình luận). Vui lòng sử dụng chức năng Khóa tài khoản thay vì xóa." });
                }

                db.Users.Remove(user);
                db.SaveChanges();

                return Json(new { success = true, message = "Đã xóa tài khoản thành công." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}