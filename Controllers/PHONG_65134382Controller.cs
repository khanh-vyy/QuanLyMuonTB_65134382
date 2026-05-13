using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QuanLyMuonTB_65134382.Data;
using QuanLyMuonTB_65134382.Models;
using PagedList;

namespace QuanLyMuonTB_65134382.Controllers
{
    public class PHONG_65134382Controller : Controller
    {
        private ToolDbContext db = new ToolDbContext();

        public ActionResult Index(string searchString, string currentFilter, int? page)
        {
            if (Session["UserRole"] == null) return RedirectToAction("Login", "Account_65134382");

            if (searchString != null) page = 1;
            else searchString = currentFilter;

            ViewBag.CurrentFilter = searchString;

            var phongs = db.PHONGs.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.Trim();
                phongs = phongs.Where(p => p.TENPHONG.Contains(searchString)
                                        || p.MAP.Contains(searchString)
                                        || p.LOAIPHONG.Contains(searchString));
            }

            int pageSize = 10;
            int pageNumber = (page ?? 1);

            return View(phongs.OrderBy(p => p.MAP).ToPagedList(pageNumber, pageSize));
        }

        public async Task<ActionResult> Details(string id, int? page)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            string cleanId = id.Trim(); 

            var phong = await db.PHONGs.FindAsync(cleanId);
            if (phong == null) return HttpNotFound();

            int pageSize = 5;
            int pageNumber = (page ?? 1);

            var devices = db.THIETBIs
                            .Where(t => t.MAP.Trim() == cleanId)
                            .OrderBy(t => t.MATB)
                            .ToPagedList(pageNumber, pageSize);

            ViewBag.PagedDevices = devices;
            return View(phong);
        }

        public ActionResult Create()
        {
            if (Session["UserRole"]?.ToString() != "1") return RedirectToAction("Index"); // Chỉ Admin mới được thêm
            return View(new PHONG { DOULUUTEN = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "MAP,TENPHONG,LOAIPHONG,DOULUUTEN")] PHONG pHONG)
        {
            if (ModelState.IsValid)
            {
                if (await db.PHONGs.AnyAsync(p => p.MAP.Trim() == pHONG.MAP.Trim()))
                {
                    ModelState.AddModelError("MAP", "Mã phòng này đã tồn tại.");
                    return View(pHONG);
                }

                db.PHONGs.Add(pHONG);
                await db.SaveChangesAsync();
                TempData["Success"] = "Khởi tạo phòng mới thành công!";
                return RedirectToAction("Index");
            }
            return View(pHONG);
        }

        public async Task<ActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            PHONG pHONG = await db.PHONGs.FindAsync(id.Trim());
            if (pHONG == null) return HttpNotFound();
            return View(pHONG);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "MAP,TENPHONG,LOAIPHONG,DOULUUTEN")] PHONG pHONG)
        {
            if (ModelState.IsValid)
            {
                db.Entry(pHONG).State = EntityState.Modified;
                await db.SaveChangesAsync();
                TempData["Success"] = "Cập nhật thông tin phòng thành công!";
                return RedirectToAction("Index");
            }
            return View(pHONG);
        }

        public async Task<ActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            PHONG pHONG = await db.PHONGs.FindAsync(id.Trim());
            if (pHONG == null) return HttpNotFound();
            return View(pHONG);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            string cleanId = id.Trim();
            PHONG pHONG = await db.PHONGs.FindAsync(cleanId);
            if (pHONG == null) return RedirectToAction("Index");
            bool hasDevices = await db.THIETBIs.AnyAsync(t => t.MAP == cleanId);
            if (hasDevices)
            {
                TempData["Error"] = "Lỗi bảo mật: Không thể xóa phòng đang có thiết bị trực thuộc!";
                return RedirectToAction("Index");
            }

            db.PHONGs.Remove(pHONG);
            await db.SaveChangesAsync();
            TempData["Success"] = "Đã gỡ bỏ phòng khỏi hệ thống!";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}