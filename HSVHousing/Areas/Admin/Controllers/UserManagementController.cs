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
        public JsonResult GetUsers(int page = 1, int pageSize = 10)
        {
            try
            {
                int skip = (page - 1) * pageSize;

                var users = db.Users
                    .Include("Role")
                    .OrderByDescending(u => u.CreatedAt)
                    .Skip(skip)
                    .Take(pageSize)
                    .Select(u => new
                    {
                        u.UserID,
                        u.FullName,
                        u.Email,
                        u.PhoneNumber,
                        u.RoleID,
                        RoleName = u.Role.RoleName,
                        u.IsActive,
                        u.CreatedAt,
                        u.LastLogin
                    })
                    .ToList();

                int totalUsers = db.Users.Count();
                int totalPages = (int)Math.Ceiling((double)totalUsers / pageSize);

                return Json(new
                {
                    users = users,
                    totalPages = totalPages,
                    currentPage = page
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: Admin/UserManagement/BanUser
        [HttpPost]
        public JsonResult BanUser(int userId)
        {
            try
            {
                var user = db.Users.Find(userId);
                if (user == null)
                    return Json(new { success = false, message = "User not found" });

                user.IsActive = false;
                db.SaveChanges();

                return Json(new { success = true, message = "User banned successfully" });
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
                    return Json(new { success = false, message = "User not found" });

                user.IsActive = true;
                db.SaveChanges();

                return Json(new { success = true, message = "User unbanned successfully" });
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
                var user = db.Users.Find(userId);
                if (user == null)
                    return Json(new { success = false, message = "User not found" });

                db.Users.Remove(user);
                db.SaveChanges();

                return Json(new { success = true, message = "User deleted successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}