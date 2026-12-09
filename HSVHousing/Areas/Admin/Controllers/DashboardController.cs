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
    public class DashboardController : BaseController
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
                var pendingListings = db.Listings.Count(l => l.Status == 0);
                var totalRoommatePosts = db.RoommatePosts.Count();
                var totalBlogPosts = db.BlogPosts.Count();
                var totalComments = db.RoommatePostComments.Count();

                // Revenue (tổng tiền cho thuê)
                var totalRevenue = db.Listings.Where(l => l.Status == 1).Sum(l => (long?)l.Price) ?? 0;

                // Average rating
                var avgRating = db.Reviews.Count() > 0 ? db.Reviews.Average(r => r.Rating) : 0;

                return Json(new
                {
                    totalUsers = totalUsers,
                    activeUsers = totalUsers - bannedUsers,
                    totalListings = totalListings,
                    approvedListings = db.Listings.Count(l => l.Status == 1),
                    pendingListings = pendingListings,
                    totalReviews = totalReviews,
                    bannedUsers = bannedUsers,
                    totalRoommatePosts = totalRoommatePosts,
                    totalBlogPosts = totalBlogPosts,
                    totalComments = totalComments,
                    totalRevenue = totalRevenue,
                    avgRating = Math.Round(avgRating, 2)
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}