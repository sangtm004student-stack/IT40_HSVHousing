using System;
using System.IO;
using System.Linq;
using System.Web;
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
            IQueryable<BlogPost> query = db.BlogPosts.Include("User");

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
        [ValidateInput(false)]
        public ActionResult Create(BlogPost blogPost, HttpPostedFileBase imageFile)
        {
            if (string.IsNullOrWhiteSpace(blogPost.Title))
                ModelState.AddModelError("Title", "Vui lòng nhập tiêu đề bài viết.");
            if (string.IsNullOrWhiteSpace(blogPost.Content))
                ModelState.AddModelError("Content", "Vui lòng nhập nội dung bài viết.");

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    string relativePath = "~/Uploads/Blog/";
                    string physicalPath = Server.MapPath(relativePath);
                    if (!Directory.Exists(physicalPath)) Directory.CreateDirectory(physicalPath);

                    string uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    imageFile.SaveAs(Path.Combine(physicalPath, uniqueName));
                    blogPost.ImagePath = relativePath + uniqueName;
                }

                blogPost.UserID = Convert.ToInt32(Session["UserID"]);
                blogPost.CreatedAt = DateTime.Now;
                if (blogPost.Status != 0 && blogPost.Status != 1)
                    blogPost.Status = 1;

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
        [ValidateInput(false)]
        public ActionResult Edit(BlogPost blogPost, HttpPostedFileBase imageFile)
        {
            if (string.IsNullOrWhiteSpace(blogPost.Title))
                ModelState.AddModelError("Title", "Vui lòng nhập tiêu đề bài viết.");
            if (string.IsNullOrWhiteSpace(blogPost.Content))
                ModelState.AddModelError("Content", "Vui lòng nhập nội dung bài viết.");

            if (ModelState.IsValid)
            {
                var existing = db.BlogPosts.Find(blogPost.PostID);
                if (existing == null)
                    return HttpNotFound();

                existing.Title = blogPost.Title;
                existing.Excerpt = blogPost.Excerpt;
                existing.Content = blogPost.Content;
                existing.Status = blogPost.Status;
                existing.LastModified = DateTime.Now;

                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    string relativePath = "~/Uploads/Blog/";
                    string physicalPath = Server.MapPath(relativePath);
                    if (!Directory.Exists(physicalPath)) Directory.CreateDirectory(physicalPath);

                    string uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    imageFile.SaveAs(Path.Combine(physicalPath, uniqueName));
                    existing.ImagePath = relativePath + uniqueName;
                }
                else if (!string.IsNullOrWhiteSpace(blogPost.ImagePath))
                {
                    existing.ImagePath = blogPost.ImagePath;
                }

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
        public JsonResult GetPosts(int? status, string search = "", int page = 1, int pageSize = 10)
        {
            IQueryable<BlogPost> query = db.BlogPosts.Include("User");

            if (status.HasValue)
            {
                query = query.Where(bp => bp.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                string kw = search.Trim().ToLower();
                query = query.Where(bp => bp.Title.ToLower().Contains(kw) || bp.User.FullName.ToLower().Contains(kw));
            }

            var totalCount = query.Count();
            var posts = query.OrderByDescending(bp => bp.CreatedAt)
                           .Skip((page - 1) * pageSize)
                           .Take(pageSize)
                           .ToList()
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

            var stats = new
            {
                total = db.BlogPosts.Count(),
                published = db.BlogPosts.Count(bp => bp.Status == 1),
                draft = db.BlogPosts.Count(bp => bp.Status == 0)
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
