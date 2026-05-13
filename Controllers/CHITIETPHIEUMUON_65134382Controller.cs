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
    public class CHITIETPHIEUMUON_65134382Controller : Controller
    {
        private ToolDbContext db = new ToolDbContext();

        public ActionResult Index(string searchString, int? page)
        {
            if (Session["UserRole"] == null) return RedirectToAction("Login", "Account_65134382");
            var details = db.CHITIETPHIEUMUONs
                .AsNoTracking()
                .Include(c => c.PHIEUMUON)
                .Include(c => c.THIETBI)
                .OrderByDescending(c => c.MAPM);

            if (!String.IsNullOrEmpty(searchString))
            {
                string search = searchString.Trim();
                details = details.Where(s => s.MAPM.Contains(search)).OrderByDescending(c => c.MAPM);
                ViewBag.CurrentSearch = search;
            }

            int pageSize = 10;
            int pageNumber = (page ?? 1);

            return View(details.ToPagedList(pageNumber, pageSize));
        }
        public async Task<ActionResult> Details(string mapm, string matb)
        {
            if (mapm == null || matb == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            string pm = mapm.Trim();
            string tb = matb.Trim();

            CHITIETPHIEUMUON detail = await db.CHITIETPHIEUMUONs.FindAsync(pm, tb);
            if (detail == null) return HttpNotFound();

            return View(detail);
        }

        public ActionResult Create()
        {
            string role = Session["UserRole"]?.ToString();
            if (role == "3" || role == null) return RedirectToAction("Index");

            ViewBag.MAPM = new SelectList(db.PHIEUMUONs.OrderByDescending(p => p.NGAYMUON), "MAPM", "MAPM");
            ViewBag.MATB = new SelectList(db.THIETBIs.Where(t => t.TRANGTHAI.Contains("Sẵn sàng")), "MATB", "MATB");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "MAPM,MATB,NGAYTRA")] CHITIETPHIEUMUON detail)
        {
            if (ModelState.IsValid)
            {
                detail.MAPM = detail.MAPM.Trim();
                detail.MATB = detail.MATB.Trim();

                var exists = await db.CHITIETPHIEUMUONs.FindAsync(detail.MAPM, detail.MATB);
                if (exists != null)
                {
                    ModelState.AddModelError("", "Thiết bị này đã có trong phiếu mượn này rồi.");
                }
                else
                {
                    db.CHITIETPHIEUMUONs.Add(detail);

                    var thietbi = await db.THIETBIs.FindAsync(detail.MATB);
                    if (thietbi != null) thietbi.TRANGTHAI = "Đang mượn";

                    await db.SaveChangesAsync();
                    TempData["Success"] = "Thêm thiết bị vào phiếu thành công!";
                    return RedirectToAction("Index");
                }
            }

            ViewBag.MAPM = new SelectList(db.PHIEUMUONs, "MAPM", "MAPM", detail.MAPM);
            ViewBag.MATB = new SelectList(db.THIETBIs, "MATB", "MATB", detail.MATB);
            return View(detail);
        }
        public async Task<ActionResult> Edit(string mapm, string matb)
        {
            if (mapm == null || matb == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            CHITIETPHIEUMUON detail = await db.CHITIETPHIEUMUONs.FindAsync(mapm.Trim(), matb.Trim());
            if (detail == null) return HttpNotFound();

            return View(detail);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "MAPM,MATB,NGAYTRA")] CHITIETPHIEUMUON detail)
        {
            if (ModelState.IsValid)
            {
                detail.MAPM = detail.MAPM.Trim();
                detail.MATB = detail.MATB.Trim();

                db.Entry(detail).State = EntityState.Modified;

                if (detail.NGAYTRA != null)
                {
                    var thietbi = await db.THIETBIs.FindAsync(detail.MATB);
                    if (thietbi != null) thietbi.TRANGTHAI = "Sẵn sàng";
                }

                await db.SaveChangesAsync();
                TempData["Success"] = "Cập nhật ngày trả máy thành công!";
                return RedirectToAction("Index");
            }
            return View(detail);
        }

        public async Task<ActionResult> Delete(string mapm, string matb)
        {
            if (mapm == null || matb == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            CHITIETPHIEUMUON detail = await db.CHITIETPHIEUMUONs.FindAsync(mapm.Trim(), matb.Trim());
            if (detail == null) return HttpNotFound();

            return View(detail);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string mapm, string matb)
        {
            CHITIETPHIEUMUON detail = await db.CHITIETPHIEUMUONs.FindAsync(mapm.Trim(), matb.Trim());

            if (detail != null)
            {
                var thietbi = await db.THIETBIs.FindAsync(detail.MATB.Trim());
                if (thietbi != null) thietbi.TRANGTHAI = "Sẵn sàng";

                db.CHITIETPHIEUMUONs.Remove(detail);
                await db.SaveChangesAsync();
                TempData["Success"] = "Đã xóa bản ghi và cập nhật lại trạng thái thiết bị!";
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}