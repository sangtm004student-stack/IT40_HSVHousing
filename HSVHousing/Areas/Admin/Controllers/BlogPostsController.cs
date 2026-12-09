using System;
using System.Linq;
using System.Web.Mvc;
using HSVHousing.Controllers;
using HSVHousing.Models;

namespace HSVHousing.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BlogPostsController : BaseController
    {
        private HSVHousingDBEntities db = new HSVHousingDBEntities();

        // GET: Admin/BlogPosts
        public ActionResult Index(int? status, int page = 1)
        {
            var query = db.BlogPosts.Include(bp => bp.User);

            if (status.HasValue)
            {
                query = query.Where(bp => bp.Status == status.Value);
            }

            var posts = query.OrderByDescending(bp => bp.CreatedAt)
                           .Skip((page - 1) * 20)
                           .Take(20)
                           .ToList();

            int totalCount = db.BlogPosts.Count();
            int totalPages = (int)Math.Ceiling((double)totalCount / 20);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.StatusFilter = status;

            return View(posts);
        }

        // GET: Admin/BlogPosts/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/BlogPosts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BlogPost blogPost)
        {
            if (ModelState.IsValid)
            {
                blogPost.UserID = Convert.ToInt32(Session["UserID"]);
                blogPost.CreatedAt = DateTime.Now;
                blogPost.Status = 1; // Admin posts are automatically published

                db.BlogPosts.Add(blogPost);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Bài viết blog đã được tạo thành công!";
                return RedirectToAction("Index");
            }

            return View(blogPost);
        }

        // GET: Admin/BlogPosts/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            var blogPost = db.BlogPosts.Find(id);
            if (blogPost == null)
                return HttpNotFound();

            return View(blogPost);
        }

        // POST: Admin/BlogPosts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BlogPost blogPost)
        {
            if (ModelState.IsValid)
            {
                blogPost.LastModified = DateTime.Now;
                db.Entry(blogPost).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();

                TempData["SuccessMessage"] = "Bài viết blog đã được cập nhật thành công!";
                return RedirectToAction("Index");
            }

            return View(blogPost);
        }

        // POST: Admin/BlogPosts/Publish/5
        [HttpPost]
        public JsonResult Publish(int id)
        {
            try
            {
                var post = db.BlogPosts.Find(id);
                if (post == null)
                    return Json(new { success = false, message = "Bài viết không tồn tại" });

                post.Status = 1;
                db.SaveChanges();

                return Json(new { success = true, message = "Bài viết đã được xuất bản" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Admin/BlogPosts/Unpublish/5
        [HttpPost]
        public JsonResult Unpublish(int id)
        {
            try
            {
                var post = db.BlogPosts.Find(id);
                if (post == null)
                    return Json(new { success = false, message = "Bài viết không tồn tại" });

                post.Status = 0;
                db.SaveChanges();

                return Json(new { success = true, message = "Bài viết đã được tạm dừng xuất bản" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Admin/BlogPosts/Delete/5
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                var post = db.BlogPosts.Find(id);
                if (post == null)
                    return Json(new { success = false, message = "Bài viết không tồn tại" });

                db.BlogPosts.Remove(post);
                db.SaveChanges();

                return Json(new { success = true, message = "Bài viết đã bị xóa" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Admin/BlogPosts/GetPosts
        public JsonResult GetPosts(int? status, int page = 1)
        {
            var query = db.BlogPosts.Include(bp => bp.User);

            if (status.HasValue)
            {
                query = query.Where(bp => bp.Status == status.Value);
            }

            var totalCount = query.Count();
            var posts = query.OrderByDescending(bp => bp.CreatedAt)
                           .Skip((page - 1) * 10)
                           .Take(10)
                           .Select(bp => new
                           {
                               bp.PostID,
                               bp.Title,
                               AuthorName = bp.User.FullName,
                               Status = bp.Status,
                               CreatedAt = bp.CreatedAt.ToString("dd/MM/yyyy"),
                               LastModified = bp.LastModified != null ? bp.LastModified.Value.ToString("dd/MM/yyyy") : "N/A",
                               StatusText = bp.Status == 0 ? "Nháp" : "Đã đăng"
                           })
                           .ToList();

            return Json(new
            {
                data = posts,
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
