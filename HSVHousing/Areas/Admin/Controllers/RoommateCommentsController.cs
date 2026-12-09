using System;
using System.Linq;
using System.Web.Mvc;
using HSVHousing.Controllers;
using HSVHousing.Models;

namespace HSVHousing.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoommateCommentsController : BaseController
    {
        private HSVHousingDBEntities db = new HSVHousingDBEntities();

        // GET: Admin/RoommateComments
        public ActionResult Index(int page = 1)
        {
            var comments = db.RoommatePostComments
                           .Include("RoommatePost")
                           .Include("User")
                           .OrderByDescending(c => c.CreatedAt)
                           .Skip((page - 1) * 20)
                           .Take(20)
                           .ToList();

            int totalCount = db.RoommatePostComments.Count();
            int totalPages = (int)Math.Ceiling((double)totalCount / 20);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(comments);
        }

        // POST: Admin/RoommateComments/Delete/5
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                var comment = db.RoommatePostComments.Find(id);
                if (comment == null)
                    return Json(new { success = false, message = "Bình luận không tồn tại" });

                db.RoommatePostComments.Remove(comment);
                db.SaveChanges();

                return Json(new { success = true, message = "Bình luận đã bị xóa" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Admin/RoommateComments/GetComments
        public JsonResult GetComments(string search = "", int page = 1, int pageSize = 10)
        {
            var query = db.RoommatePostComments.Include("RoommatePost").Include("User").AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                string kw = search.Trim().ToLower();
                query = query.Where(c => c.User.FullName.ToLower().Contains(kw)
                    || c.RoommatePost.Title.ToLower().Contains(kw)
                    || c.Content.ToLower().Contains(kw));
            }

            var totalCount = query.Count();
            var rawComments = query.OrderByDescending(c => c.CreatedAt)
                                   .Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .Select(c => new
                                   {
                                       c.CommentID,
                                       UserName = c.User.FullName,
                                       PostTitle = c.RoommatePost.Title,
                                       c.Content,
                                       c.CreatedAt,
                                       IsReply = c.ParentCommentID.HasValue
                                   })
                                   .ToList();

            var comments = rawComments.Select(c => new
            {
                c.CommentID,
                c.UserName,
                c.PostTitle,
                c.Content,
                CreatedAt = c.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                c.IsReply
            }).ToList();

            var todayStart = DateTime.Today;
            var tomorrowStart = todayStart.AddDays(1);
            var stats = new
            {
                total = db.RoommatePostComments.Count(),
                replies = db.RoommatePostComments.Count(c => c.ParentCommentID.HasValue),
                today = db.RoommatePostComments.Count(c => c.CreatedAt >= todayStart && c.CreatedAt < tomorrowStart)
            };

            return Json(new
            {
                data = comments,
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
