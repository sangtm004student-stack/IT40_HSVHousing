using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using HSVHousing.Models;

namespace HSVHousing.Controllers
{
    [Authorize]
    public class ManageController : BaseController
    {
        private HSVHousingDBEntities db = new HSVHousingDBEntities();

        // GET: /Manage/
        public ActionResult Index()
        {
            if (Session["RoleID"] == null)
            {
                return RedirectToAction("Logout", "Account");
            }

            var roleId = Convert.ToInt32(Session["RoleID"]);

            if (roleId == 2) 
            {
                return RedirectToAction("MyListings");
            }
            else if (roleId == 1) 
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }

            return RedirectToAction("EditProfile");
        }

        // GET: /Manage/EditProfile
        // Hiển thị form cho người dùng chỉnh sửa thông tin cá nhân.
        public ActionResult EditProfile()
        {
            var currentUserId = Convert.ToInt32(Session["UserID"]);
            var user = db.Users.Find(currentUserId);
            if (user == null) return HttpNotFound();

            var model = new EditProfileViewModel
            {
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber
            };
            return View(model);
        }

        // POST: /Manage/EditProfile
        // Xử lý việc cập nhật thông tin cá nhân.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProfile(EditProfileViewModel model)
        {
            if (ModelState.IsValid)
            {
                var currentUserId = Convert.ToInt32(Session["UserID"]);
                var userToUpdate = db.Users.Find(currentUserId);
                if (userToUpdate != null)
                {
                    userToUpdate.FullName = model.FullName;
                    userToUpdate.PhoneNumber = model.PhoneNumber;
                    db.Entry(userToUpdate).State = EntityState.Modified;
                    db.SaveChanges();

                    // Cập nhật lại Session để header hiển thị tên mới ngay lập tức
                    Session["FullName"] = userToUpdate.FullName;

                    TempData["SuccessMessage"] = "Hồ sơ của bạn đã được cập nhật thành công!";
                    return RedirectToAction("Index");
                }
            }
            // Nếu có lỗi validation, hiển thị lại form
            return View(model);
        }

        // =============================================================
        // CÁC CHỨC NĂNG DÀNH RIÊNG CHO CHỦ TRỌ (LANDLORD)
        // =============================================================

        // GET: /Manage/MyListings
        // Hiển thị danh sách các tin đăng của chính chủ trọ đang đăng nhập.
        public ActionResult MyListings()
        {
            if (Convert.ToInt32(Session["RoleID"]) != 2) return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Chỉ Chủ trọ mới có quyền truy cập chức năng này.");

            var currentUserId = Convert.ToInt32(Session["UserID"]);
            var myListings = db.Listings
                               .Where(l => l.UserID == currentUserId)
                               .OrderByDescending(l => l.CreatedAt)
                               .Include(l => l.Category)
                               .ToList();
            return View(myListings);
        }

        private void PopulateListingDropdowns(ListingFormViewModel viewModel, int? districtId = null, int? wardId = null, int? categoryId = null)
        {
            viewModel.CategoryList = new SelectList(db.Categories.OrderBy(c => c.CategoryName), "CategoryID", "CategoryName", categoryId);
            viewModel.DistrictList = new SelectList(db.Districts.OrderBy(d => d.DistrictName), "DistrictID", "DistrictName", districtId);

            var wardsQuery = db.Wards.AsQueryable();
            if (districtId.HasValue && districtId.Value > 0)
            {
                wardsQuery = wardsQuery.Where(w => w.DistrictID == districtId.Value);
            }
            viewModel.WardList = new SelectList(wardsQuery.OrderBy(w => w.WardName), "WardID", "WardName", wardId);
            viewModel.AvailableAmenities = db.Amenities.OrderBy(a => a.AmenityName).ToList();
        }

        private void SaveListingImages(int listingId, IEnumerable<HttpPostedFileBase> files)
        {
            if (files == null) return;
            string relativePath = "~/Uploads/Listings/";
            string physicalPath = Server.MapPath(relativePath);
            if (!Directory.Exists(physicalPath)) Directory.CreateDirectory(physicalPath);

            bool hasPrimary = db.ListingImages.Any(i => i.ListingID == listingId && i.IsPrimary);
            foreach (var file in files)
            {
                if (file != null && file.ContentLength > 0)
                {
                    string uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    file.SaveAs(Path.Combine(physicalPath, uniqueName));
                    db.ListingImages.Add(new ListingImage
                    {
                        ListingID = listingId,
                        ImagePath = relativePath + uniqueName,
                        IsPrimary = !hasPrimary
                    });
                    hasPrimary = true;
                }
            }
        }

        // GET: /Manage/CreateListing
        // Hiển thị form để đăng tin mới.
        public ActionResult CreateListing()
        {
            if (Convert.ToInt32(Session["RoleID"]) != 2) return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            var viewModel = new ListingFormViewModel();
            PopulateListingDropdowns(viewModel);
            return View(viewModel);
        }

        // POST: /Manage/CreateListing
        // Xử lý việc lưu tin đăng mới vào CSDL.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateListing(ListingFormViewModel viewModel)
        {
            if (Convert.ToInt32(Session["RoleID"]) != 2) return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            if (ModelState.IsValid)
            {
                var newListing = new Listing
                {
                    Title = viewModel.Title,
                    Description = viewModel.Description,
                    Price = viewModel.Price,
                    Area = (float)viewModel.Area,
                    MaxOccupancy = viewModel.MaxOccupancy,
                    AddressStreet = viewModel.AddressStreet,
                    WardID = viewModel.WardID,
                    CategoryID = viewModel.CategoryID,
                    UserID = Convert.ToInt32(Session["UserID"]),
                    Status = 0, // 0 = Chờ duyệt
                    CreatedAt = DateTime.Now,
                    ViewCount = 0
                };

                if (viewModel.SelectedAmenityIds != null && viewModel.SelectedAmenityIds.Any())
                {
                    var amenities = db.Amenities.Where(a => viewModel.SelectedAmenityIds.Contains(a.AmenityID)).ToList();
                    foreach (var amenity in amenities)
                    {
                        newListing.Amenities.Add(amenity);
                    }
                }

                db.Listings.Add(newListing);
                db.SaveChanges();

                SaveListingImages(newListing.ListingID, viewModel.ImageFiles);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Đăng tin thành công! Tin của bạn đang chờ phê duyệt.";
                return RedirectToAction("MyListings");
            }

            PopulateListingDropdowns(viewModel, viewModel.DistrictID, viewModel.WardID, viewModel.CategoryID);
            return View(viewModel);
        }

        // GET: /Manage/EditListing/5
        // Hiển thị form để sửa một tin đăng đã có.
        public ActionResult EditListing(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Listing listing = db.Listings
                .Include(l => l.Ward)
                .Include(l => l.Amenities)
                .Include(l => l.ListingImages)
                .FirstOrDefault(l => l.ListingID == id);
            if (listing == null) return HttpNotFound();

            var currentUserId = Convert.ToInt32(Session["UserID"]);
            if (listing.UserID != currentUserId) return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            var viewModel = new ListingFormViewModel
            {
                ListingID = listing.ListingID,
                Title = listing.Title,
                Description = listing.Description,
                Price = listing.Price,
                Area = (double)listing.Area,
                MaxOccupancy = listing.MaxOccupancy,
                AddressStreet = listing.AddressStreet,
                DistrictID = listing.Ward != null ? (int?)listing.Ward.DistrictID : null,
                WardID = listing.WardID,
                CategoryID = listing.CategoryID,
                IsRented = listing.Status == 3,
                SelectedAmenityIds = listing.Amenities.Select(a => a.AmenityID).ToList(),
                ExistingImages = listing.ListingImages.ToList()
            };

            PopulateListingDropdowns(viewModel, viewModel.DistrictID, listing.WardID, listing.CategoryID);
            return View(viewModel);
        }

        // POST: /Manage/EditListing/5
        // Xử lý việc cập nhật tin đăng.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditListing(ListingFormViewModel viewModel)
        {
            var listingToUpdate = db.Listings
                .Include(l => l.Amenities)
                .Include(l => l.ListingImages)
                .FirstOrDefault(l => l.ListingID == viewModel.ListingID);
            if (listingToUpdate == null) return HttpNotFound();

            var currentUserId = Convert.ToInt32(Session["UserID"]);
            if (listingToUpdate.UserID != currentUserId) return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            if (ModelState.IsValid)
            {
                listingToUpdate.Title = viewModel.Title;
                listingToUpdate.Description = viewModel.Description;
                listingToUpdate.Price = viewModel.Price;
                listingToUpdate.Area = (float)viewModel.Area;
                listingToUpdate.MaxOccupancy = viewModel.MaxOccupancy;
                listingToUpdate.AddressStreet = viewModel.AddressStreet;
                listingToUpdate.WardID = viewModel.WardID;
                listingToUpdate.CategoryID = viewModel.CategoryID;
                listingToUpdate.Status = viewModel.IsRented ? 3 : 0; // 3 = Đã cho thuê, hoặc gửi duyệt lại
                listingToUpdate.LastModified = DateTime.Now;

                // Cập nhật tiện ích
                listingToUpdate.Amenities.Clear();
                if (viewModel.SelectedAmenityIds != null && viewModel.SelectedAmenityIds.Any())
                {
                    var selectedAmenities = db.Amenities.Where(a => viewModel.SelectedAmenityIds.Contains(a.AmenityID)).ToList();
                    foreach (var amenity in selectedAmenities)
                    {
                        listingToUpdate.Amenities.Add(amenity);
                    }
                }

                // Xóa các ảnh được chọn xóa
                if (viewModel.DeleteImageIds != null && viewModel.DeleteImageIds.Any())
                {
                    var imagesToDelete = listingToUpdate.ListingImages.Where(i => viewModel.DeleteImageIds.Contains(i.ImageID)).ToList();
                    foreach (var img in imagesToDelete)
                    {
                        db.ListingImages.Remove(img);
                    }
                }

                // Lưu ảnh mới nếu có
                SaveListingImages(listingToUpdate.ListingID, viewModel.ImageFiles);

                db.SaveChanges();
                TempData["SuccessMessage"] = viewModel.IsRented
                    ? "Đã cập nhật trạng thái Đã cho thuê!"
                    : "Cập nhật thành công! Tin đã được gửi để duyệt lại.";
                return RedirectToAction("MyListings");
            }

            viewModel.ExistingImages = listingToUpdate.ListingImages.ToList();
            PopulateListingDropdowns(viewModel, viewModel.DistrictID, viewModel.WardID, viewModel.CategoryID);
            return View(viewModel);
        }

        // GET: /Manage/DeleteListing/5
        // Hiển thị trang xác nhận xóa.
        public ActionResult DeleteListing(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Listing listing = db.Listings.Include(l => l.Ward.District).FirstOrDefault(l => l.ListingID == id);
            if (listing == null) return HttpNotFound();

            var currentUserId = Convert.ToInt32(Session["UserID"]);
            if (listing.UserID != currentUserId) return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            return View(listing);
        }

        // POST: /Manage/DeleteListing/5
        // Thực hiện hành động xóa.
        [HttpPost, ActionName("DeleteListing")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Listing listing = db.Listings.Find(id);
            if (listing == null) return HttpNotFound();

            var currentUserId = Convert.ToInt32(Session["UserID"]);
            if (listing.UserID != currentUserId) return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            db.Listings.Remove(listing);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Đã xóa tin đăng thành công!";
            return RedirectToAction("MyListings");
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

