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
    public class NGANH_65134382Controller : Controller
    {
        private ToolDbContext db = new ToolDbContext();

        public ActionResult Index(string searchString, int? page)
        {
            var nganhs = db.NGANHs.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.Trim().ToLower();
                nganhs = nganhs.Where(n => n.TENNGANH.ToLower().Contains(searchString)
                                      || n.MANGANH.ToLower().Contains(searchString));
                ViewBag.CurrentSearch = searchString;
            }

            nganhs = nganhs.OrderBy(n => n.MANGANH);

 
            int pageSize = 10; 
            int pageNumber = (page ?? 1);

            return View(nganhs.ToPagedList(pageNumber, pageSize));
        }

        public async Task<ActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            NGANH nGANH = await db.NGANHs.FindAsync(id);
            if (nGANH == null)
            {
                return HttpNotFound();
            }
            return View(nGANH);
        }
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "MANGANH,TENNGANH")] NGANH nGANH)
        {
            if (ModelState.IsValid)
            {
                var exists = await db.NGANHs.AnyAsync(n => n.MANGANH == nGANH.MANGANH);
                if (exists)
                {
                    ModelState.AddModelError("MANGANH", "Mã ngành này đã tồn tại.");
                    return View(nGANH);
                }

                db.NGANHs.Add(nGANH);
                await db.SaveChangesAsync();
                TempData["Success"] = "Thêm mới ngành thành công!";
                return RedirectToAction("Index");
            }

            return View(nGANH);
        }

        public async Task<ActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            NGANH nGANH = await db.NGANHs.FindAsync(id);
            if (nGANH == null)
            {
                return HttpNotFound();
            }
            return View(nGANH);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "MANGANH,TENNGANH")] NGANH nGANH)
        {
            if (ModelState.IsValid)
            {
                db.Entry(nGANH).State = EntityState.Modified;
                await db.SaveChangesAsync();
                TempData["Success"] = "Cập nhật ngành thành công!";
                return RedirectToAction("Index");
            }
            return View(nGANH);
        }

        public async Task<ActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            NGANH nGANH = await db.NGANHs.FindAsync(id);
            if (nGANH == null)
            {
                return HttpNotFound();
            }
            return View(nGANH);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            NGANH nGANH = await db.NGANHs.FindAsync(id);
            try
            {
                db.NGANHs.Remove(nGANH);
                await db.SaveChangesAsync();
                TempData["Success"] = "Xóa ngành thành công!";
            }
            catch (Exception)
            {
                TempData["Error"] = "Không thể xóa ngành này vì đang có dữ liệu liên quan!";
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