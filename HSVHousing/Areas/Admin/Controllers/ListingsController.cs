using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using HSVHousing.Controllers;
using HSVHousing.Models;

namespace HSVHousing.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ListingsController : BaseController
    {
        private HSVHousingDBEntities db = new HSVHousingDBEntities();

        // GET: Admin/Listings
        public ActionResult Index(int? status, int page = 1)
        {
            var query = db.Listings.Include(l => l.User).Include(l => l.Category);

            if (status.HasValue)
            {
                query = query.Where(l => l.Status == status.Value);
            }

            var listings = query.OrderByDescending(l => l.CreatedAt)
                              .Skip((page - 1) * 20)
                              .Take(20)
                              .ToList();

            int totalCount = db.Listings.Count();
            int totalPages = (int)Math.Ceiling((double)totalCount / 20);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.StatusFilter = status;

            return View(listings);
        }

        // POST: Admin/Listings/Approve/5
        [HttpPost]
        public JsonResult Approve(int id)
        {
            try
            {
                var listing = db.Listings.Find(id);
                if (listing == null)
                    return Json(new { success = false, message = "Tin đăng không tồn tại" });

                listing.Status = 1;
                listing.LastModified = DateTime.Now;
                db.SaveChanges();

                return Json(new { success = true, message = "Tin đăng đã được duyệt" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Admin/Listings/Reject/5
        [HttpPost]
        public JsonResult Reject(int id, string reason = "")
        {
            try
            {
                var listing = db.Listings.Find(id);
                if (listing == null)
                    return Json(new { success = false, message = "Tin đăng không tồn tại" });

                listing.Status = 2;
                listing.LastModified = DateTime.Now;
                db.SaveChanges();

                return Json(new { success = true, message = "Tin đăng đã bị từ chối" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Admin/Listings/Delete/5
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                var listing = db.Listings.Find(id);
                if (listing == null)
                    return Json(new { success = false, message = "Tin đăng không tồn tại" });

                db.Listings.Remove(listing);
                db.SaveChanges();

                return Json(new { success = true, message = "Tin đăng đã bị xóa" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Admin/Listings/GetListings
        public JsonResult GetListings(int? status, string search = "", int page = 1, int pageSize = 10)
        {
            var query = db.Listings.Include(l => l.User).Include(l => l.Category);

            if (status.HasValue)
            {
                query = query.Where(l => l.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                string kw = search.Trim().ToLower();
                query = query.Where(l => l.Title.ToLower().Contains(kw) || l.User.FullName.ToLower().Contains(kw));
            }

            var totalCount = query.Count();
            var rawListings = query.OrderByDescending(l => l.CreatedAt)
                                   .Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .Select(l => new
                                   {
                                       l.ListingID,
                                       l.Title,
                                       l.Price,
                                       l.Area,
                                       UserName = l.User.FullName,
                                       Category = l.Category.CategoryName,
                                       l.Status,
                                       l.CreatedAt
                                   })
                                   .ToList();

            var listings = rawListings.Select(l => new
            {
                l.ListingID,
                l.Title,
                l.Price,
                l.Area,
                l.UserName,
                l.Category,
                l.Status,
                CreatedAt = l.CreatedAt.ToString("dd/MM/yyyy"),
                StatusText = l.Status == 0 ? "Chờ duyệt" : (l.Status == 1 ? "Đã duyệt" : (l.Status == 2 ? "Từ chối" : "Cho thuê"))
            }).ToList();

            var stats = new
            {
                pending = db.Listings.Count(l => l.Status == 0),
                approved = db.Listings.Count(l => l.Status == 1),
                rejected = db.Listings.Count(l => l.Status == 2),
                rented = db.Listings.Count(l => l.Status == 3)
            };

            return Json(new
            {
                data = listings,
                totalCount = totalCount,
                totalPages = Math.Ceiling((double)totalCount / pageSize),
                stats = stats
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
