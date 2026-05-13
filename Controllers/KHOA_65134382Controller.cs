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
    public class KHOA_65134382Controller : Controller
    {
        private ToolDbContext db = new ToolDbContext();

        public ActionResult Index(string searchString, int? page)
        {
            var khoas = db.KHOAs.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.Trim().ToLower();
                khoas = khoas.Where(k => k.TENKHOA.ToLower().Contains(searchString)
                                      || k.MAKHOA.ToLower().Contains(searchString));
                ViewBag.CurrentSearch = searchString;
            }

            khoas = khoas.OrderBy(k => k.MAKHOA);

            int pageSize = 10; 
            int pageNumber = (page ?? 1); 

            return View(khoas.ToPagedList(pageNumber, pageSize));
        }

        public async Task<ActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            KHOA kHOA = await db.KHOAs.FindAsync(id);
            if (kHOA == null)
            {
                return HttpNotFound();
            }
            return View(kHOA);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "MAKHOA,TENKHOA")] KHOA kHOA)
        {
            if (ModelState.IsValid)
            {
                var exists = await db.KHOAs.AnyAsync(k => k.MAKHOA == kHOA.MAKHOA);
                if (exists)
                {
                    ModelState.AddModelError("MAKHOA", "Mã khoa này đã tồn tại trong hệ thống.");
                    return View(kHOA);
                }

                db.KHOAs.Add(kHOA);
                await db.SaveChangesAsync();
                TempData["Success"] = "Thêm mới khoa thành công!";
                return RedirectToAction("Index");
            }

            return View(kHOA);
        }

        public async Task<ActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            KHOA kHOA = await db.KHOAs.FindAsync(id);
            if (kHOA == null)
            {
                return HttpNotFound();
            }
            return View(kHOA);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "MAKHOA,TENKHOA")] KHOA kHOA)
        {
            if (ModelState.IsValid)
            {
                db.Entry(kHOA).State = EntityState.Modified;
                await db.SaveChangesAsync();
                TempData["Success"] = "Cập nhật thông tin khoa thành công!";
                return RedirectToAction("Index");
            }
            return View(kHOA);
        }

        public async Task<ActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            KHOA kHOA = await db.KHOAs.FindAsync(id);
            if (kHOA == null)
            {
                return HttpNotFound();
            }
            return View(kHOA);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            KHOA kHOA = await db.KHOAs.FindAsync(id);
            if (kHOA == null) return HttpNotFound();

            try
            {
                db.KHOAs.Remove(kHOA);
                await db.SaveChangesAsync();
                TempData["Success"] = "Xóa khoa thành công!";
            }
            catch (Exception)
            {
                TempData["Error"] = "Không thể xóa khoa này vì đã có dữ liệu liên quan (Lớp hoặc Sinh viên)!";
            }

            return RedirectToAction("Index");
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