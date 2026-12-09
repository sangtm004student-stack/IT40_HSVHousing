using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HSVHousing.Models;

namespace HSVHousing.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private HSVHousingDBEntities db = new HSVHousingDBEntities();

        // GET: Admin/Dashboard
        public ActionResult Index()
        {
            return View();
        }

        // GET: Admin/Dashboard/GetStatistics
        [HttpGet]
        public JsonResult GetStatistics()
        {
            try
            {
                var totalUsers = db.Users.Count();
                var totalListings = db.Listings.Count();
                var totalReviews = db.Reviews.Count();
                var bannedUsers = db.Users.Count(u => !u.IsActive);

                return Json(new
                {
                    totalUsers = totalUsers,
                    totalListings = totalListings,
                    totalReviews = totalReviews,
                    bannedUsers = bannedUsers
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}