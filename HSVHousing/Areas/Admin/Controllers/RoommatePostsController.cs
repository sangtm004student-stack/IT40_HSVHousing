using System;
using System.Linq;
using System.Web.Mvc;
using HSVHousing.Controllers;
using HSVHousing.Models;

namespace HSVHousing.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoommatePostsController : BaseController
    {
        private HSVHousingDBEntities db = new HSVHousingDBEntities();

        // GET: Admin/RoommatePosts
        public ActionResult Index(int? status, int page = 1)
        {
            IQueryable<RoommatePost> query = db.RoommatePosts.Include("User");

            if (status.HasValue)
            {
                query = query.Where(rp => rp.Status == status.Value);
            }

            var posts = query.OrderByDescending(rp => rp.CreatedAt)
                           .Skip((page - 1) * 20)
                           .Take(20)
                           .ToList();

            int totalCount = db.RoommatePosts.Count();
            int totalPages = (int)Math.Ceiling((double)totalCount / 20);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.StatusFilter = status;

            return View(posts);
        }

        // POST: Admin/RoommatePosts/Approve/5
        [HttpPost]
        public JsonResult Approve(int id)
        {
            try
            {
                var post = db.RoommatePosts.Find(id);
                if (post == null)
                    return Json(new { success = false, message = "Tin không tồn tại" });

                post.Status = 1;
                db.SaveChanges();

                return Json(new { success = true, message = "Tin tìm bạn ở ghép đã được duyệt" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Admin/RoommatePosts/Reject/5
        [HttpPost]
        public JsonResult Reject(int id)
        {
            try
            {
                var post = db.RoommatePosts.Find(id);
                if (post == null)
                    return Json(new { success = false, message = "Tin không tồn tại" });

                post.Status = 2;
                db.SaveChanges();

                return Json(new { success = true, message = "Tin tìm bạn ở ghép đã bị từ chối" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Admin/RoommatePosts/Delete/5
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                var post = db.RoommatePosts.Find(id);
                if (post == null)
                    return Json(new { success = false, message = "Tin không tồn tại" });

                db.RoommatePosts.Remove(post);
                db.SaveChanges();

                return Json(new { success = true, message = "Tin tìm bạn ở ghép đã bị xóa" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Admin/RoommatePosts/GetPosts
        public JsonResult GetPosts(int? status, string search = "", int page = 1, int pageSize = 10)
        {
            IQueryable<RoommatePost> query = db.RoommatePosts.Include("User");

            if (status.HasValue)
            {
                query = query.Where(rp => rp.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                string kw = search.Trim().ToLower();
                query = query.Where(rp => rp.Title.ToLower().Contains(kw)
                    || rp.User.FullName.ToLower().Contains(kw)
                    || (rp.DesiredArea != null && rp.DesiredArea.ToLower().Contains(kw)));
            }

            var totalCount = query.Count();
            var rawPosts = query.OrderByDescending(rp => rp.CreatedAt)
                                .Skip((page - 1) * pageSize)
                                .Take(pageSize)
                                .Select(rp => new
                                {
                                    rp.PostID,
                                    rp.Title,
                                    UserName = rp.User.FullName,
                                    rp.DesiredArea,
                                    rp.GenderPreference,
                                    rp.Status,
                                    rp.CreatedAt,
                                    CommentCount = rp.RoommatePostComments.Count()
                                })
                                .ToList();

            var posts = rawPosts.Select(rp => new
            {
                rp.PostID,
                rp.Title,
                rp.UserName,
                rp.DesiredArea,
                rp.GenderPreference,
                rp.Status,
                CreatedAt = rp.CreatedAt.ToString("dd/MM/yyyy"),
                StatusText = rp.Status == 0 ? "Chờ duyệt" : (rp.Status == 1 ? "Đã duyệt" : "Từ chối"),
                rp.CommentCount
            }).ToList();

            var stats = new
            {
                total = db.RoommatePosts.Count(),
                pending = db.RoommatePosts.Count(rp => rp.Status == 0),
                approved = db.RoommatePosts.Count(rp => rp.Status == 1),
                rejected = db.RoommatePosts.Count(rp => rp.Status == 2)
            };

            return Json(new
            {
                data = posts,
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
