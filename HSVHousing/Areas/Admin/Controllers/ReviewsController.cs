using System;
using System.Linq;
using System.Web.Mvc;
using HSVHousing.Controllers;
using HSVHousing.Models;

namespace HSVHousing.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReviewsController : BaseController
    {
        private HSVHousingDBEntities db = new HSVHousingDBEntities();

        // GET: Admin/Reviews
        public ActionResult Index(int page = 1)
        {
            var reviews = db.Reviews.Include("User").Include("Listing")
                                   .OrderByDescending(r => r.CreatedAt)
                                   .Skip((page - 1) * 20)
                                   .Take(20)
                                   .ToList();

            int totalCount = db.Reviews.Count();
            int totalPages = (int)Math.Ceiling((double)totalCount / 20);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(reviews);
        }

        // POST: Admin/Reviews/Delete/5
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                var review = db.Reviews.Find(id);
                if (review == null)
                    return Json(new { success = false, message = "Review không tồn tại" });

                db.Reviews.Remove(review);
                db.SaveChanges();

                return Json(new { success = true, message = "Review đã bị xóa" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Admin/Reviews/GetReviews
        public JsonResult GetReviews(int page = 1)
        {
            var totalCount = db.Reviews.Count();
            var reviews = db.Reviews.Include("User").Include("Listing")
                                   .OrderByDescending(r => r.CreatedAt)
                                   .Skip((page - 1) * 10)
                                   .Take(10)
                                   .Select(r => new
                                   {
                                       r.ReviewID,
                                       UserName = r.User.FullName,
                                       ListingTitle = r.Listing.Title,
                                       r.Rating,
                                       r.Comment,
                                       CreatedAt = r.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                                   })
                                   .ToList();

            return Json(new
            {
                data = reviews,
                totalCount = totalCount,
                totalPages = Math.Ceiling((double)totalCount / 10)
            }, JsonRequestBehavior.AllowGet);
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
