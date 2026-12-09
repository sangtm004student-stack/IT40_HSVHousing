using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using HSVHousing.Models;
using HSVHousing.Controllers;

namespace HSVHousing.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ContentModerationController : BaseController
    {
        private HSVHousingDBEntities db = new HSVHousingDBEntities();

        // GET: Admin/ContentModeration
        public ActionResult Index()
        {
            return View();
        }

        // GET: Admin/ContentModeration/GetModerationData
        [HttpGet]
        public JsonResult GetModerationData()
        {
            try
            {
                var pendingListings = db.Listings
                    .Include(l => l.User)
                    .Include(l => l.Category)
                    .Where(l => l.Status == 0)
                    .OrderByDescending(l => l.CreatedAt)
                    .Take(50)
                    .Select(l => new
                    {
                        l.ListingID,
                        l.Title,
                        OwnerName = l.User.FullName,
                        CategoryName = l.Category.CategoryName,
                        l.Price,
                        l.CreatedAt
                    })
                    .ToList()
                    .Select(l => new
                    {
                        l.ListingID,
                        l.Title,
                        l.OwnerName,
                        l.CategoryName,
                        l.Price,
                        CreatedAt = l.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                    }).ToList();

                var pendingRoommates = db.RoommatePosts
                    .Include(rp => rp.User)
                    .Where(rp => rp.Status == 0)
                    .OrderByDescending(rp => rp.CreatedAt)
                    .Take(50)
                    .Select(rp => new
                    {
                        rp.PostID,
                        rp.Title,
                        AuthorName = rp.User.FullName,
                        rp.DesiredArea,
                        rp.CreatedAt
                    })
                    .ToList()
                    .Select(rp => new
                    {
                        rp.PostID,
                        rp.Title,
                        rp.AuthorName,
                        rp.DesiredArea,
                        CreatedAt = rp.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                    }).ToList();

                var recentReviews = db.Reviews
                    .Include(r => r.User)
                    .Include(r => r.Listing)
                    .OrderByDescending(r => r.CreatedAt)
                    .Take(30)
                    .Select(r => new
                    {
                        r.ReviewID,
                        AuthorName = r.User.FullName,
                        ListingTitle = r.Listing.Title,
                        r.Comment,
                        r.Rating,
                        r.CreatedAt
                    })
                    .ToList()
                    .Select(r => new
                    {
                        r.ReviewID,
                        r.AuthorName,
                        r.ListingTitle,
                        r.Comment,
                        r.Rating,
                        CreatedAt = r.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                    }).ToList();

                var recentComments = db.RoommatePostComments
                    .Include(c => c.User)
                    .Include(c => c.RoommatePost)
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(30)
                    .Select(c => new
                    {
                        c.CommentID,
                        AuthorName = c.User.FullName,
                        PostTitle = c.RoommatePost.Title,
                        c.Content,
                        c.CreatedAt
                    })
                    .ToList()
                    .Select(c => new
                    {
                        c.CommentID,
                        rPostTitle = c.PostTitle,
                        c.AuthorName,
                        c.Content,
                        CreatedAt = c.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                    }).ToList();

                return Json(new
                {
                    success = true,
                    pendingListings,
                    pendingRoommates,
                    recentReviews,
                    recentComments
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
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