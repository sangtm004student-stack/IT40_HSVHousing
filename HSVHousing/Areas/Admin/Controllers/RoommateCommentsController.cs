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
        public JsonResult GetComments(int page = 1)
        {
            var totalCount = db.RoommatePostComments.Count();
            var comments = db.RoommatePostComments
                           .Include("RoommatePost")
                           .Include("User")
                           .OrderByDescending(c => c.CreatedAt)
                           .Skip((page - 1) * 10)
                           .Take(10)
                           .Select(c => new
                           {
                               c.CommentID,
                               UserName = c.User.FullName,
                               PostTitle = c.RoommatePost.Title,
                               c.Content,
                               CreatedAt = c.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                               IsReply = c.ParentCommentID.HasValue
                           })
                           .ToList();

            return Json(new
            {
                data = comments,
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
