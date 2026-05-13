using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.IO;
using QuanLyMuonTB_65134382.Data;
using QuanLyMuonTB_65134382.Models;
using PagedList;

namespace QuanLyMuonTB_65134382.Controllers
{
    public class DONGTHIETBI_65134382Controller : Controller
    {
        private ToolDbContext db = new ToolDbContext();
        public async Task<ActionResult> Index(string searchString, int? page)
        {
            var query = db.DONGTHIETBIs.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.Trim();
                query = query.Where(d => d.TENDONGTB.Contains(searchString) || d.MADONGTB.Contains(searchString));
            }
            int pageSize = 10;
            int pageNumber = (page ?? 1);
            var result = await query.OrderBy(d => d.MADONGTB).ToListAsync();
            return View(result.ToPagedList(pageNumber, pageSize));
        }

        public async Task<ActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var dONGTHIETBI = await db.DONGTHIETBIs.FindAsync(id.Trim());
            if (dONGTHIETBI == null) return HttpNotFound();
            return View(dONGTHIETBI);
        }

        public ActionResult Create() { return View(); }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "MADONGTB,TENDONGTB,SOLUONG,MOTA")] DONGTHIETBI dONGTHIETBI, HttpPostedFileBase uploadAnh)
        {
            if (ModelState.IsValid)
            {
                dONGTHIETBI.MADONGTB = dONGTHIETBI.MADONGTB.Trim();
                if (uploadAnh != null && uploadAnh.ContentLength > 0)
                {
                    string fileName = "DongTB_" + dONGTHIETBI.MADONGTB + Path.GetExtension(uploadAnh.FileName);
                    uploadAnh.SaveAs(Path.Combine(Server.MapPath("~/Images/"), fileName));
                    dONGTHIETBI.HINHANH = fileName;
                }
                db.DONGTHIETBIs.Add(dONGTHIETBI);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(dONGTHIETBI);
        }

        public async Task<ActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var dONGTHIETBI = await db.DONGTHIETBIs.FindAsync(id.Trim());
            if (dONGTHIETBI == null) return HttpNotFound();
            return View(dONGTHIETBI);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "MADONGTB,TENDONGTB,HINHANH,SOLUONG,MOTA")] DONGTHIETBI dONGTHIETBI, HttpPostedFileBase uploadAnh)
        {
            if (ModelState.IsValid)
            {
                db.Entry(dONGTHIETBI).State = EntityState.Modified;

                if (uploadAnh != null && uploadAnh.ContentLength > 0)
                {
                    string fileName = "DongTB_" + dONGTHIETBI.MADONGTB.Trim() + Path.GetExtension(uploadAnh.FileName);
                    uploadAnh.SaveAs(Path.Combine(Server.MapPath("~/Images/"), fileName));
                    dONGTHIETBI.HINHANH = fileName;
                }
                else
                {
                    db.Entry(dONGTHIETBI).Property(x => x.HINHANH).IsModified = false;
                }

                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(dONGTHIETBI);
        }

        public async Task<ActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var dONGTHIETBI = await db.DONGTHIETBIs.FindAsync(id.Trim());
            if (dONGTHIETBI == null) return HttpNotFound();
            return View(dONGTHIETBI);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            try
            {
                var dONGTHIETBI = await db.DONGTHIETBIs.FindAsync(id.Trim());
                if (dONGTHIETBI != null)
                {
                    if (!string.IsNullOrEmpty(dONGTHIETBI.HINHANH))
                    {
                        string fullPath = Request.MapPath("~/Images/" + dONGTHIETBI.HINHANH);
                        if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
                    }
                    db.DONGTHIETBIs.Remove(dONGTHIETBI);
                    await db.SaveChangesAsync();
                }
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                TempData["Error"] = "Không thể xóa vì dòng thiết bị đang được sử dụng!";
                return RedirectToAction("Index");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}