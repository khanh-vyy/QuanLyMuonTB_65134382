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
    public class CHITIETPHIEUSUA_65134382Controller : Controller
    {
        private ToolDbContext db = new ToolDbContext();

        public ActionResult Index(string searchString, int? page, string currentFilter, string maPhieu)
        {

            if (string.IsNullOrEmpty(maPhieu))
            {
                maPhieu = currentFilter;
            }

            if (searchString != null) page = 1;

            ViewBag.CurrentMaPhieu = maPhieu;
            ViewBag.CurrentFilter = searchString;

            var list = db.CHITIETPHIEUSUAs.Include(c => c.PHIEUSUA).Include(c => c.THIETBI).AsQueryable();
            if (!String.IsNullOrEmpty(maPhieu))
            {
                string cleanId = maPhieu.Trim();
                list = list.Where(s => s.MAPS.Trim() == cleanId);

                var phieu = db.PHIEUSUAs.FirstOrDefault(p => p.MAPS.Trim() == cleanId);
                ViewBag.TenPhieu = phieu != null ? phieu.MAPS : maPhieu;
            }

            if (!String.IsNullOrEmpty(searchString))
            {
                list = list.Where(s => s.MATB.Contains(searchString) ||
                                     s.THIETBI.MADONGTB.Contains(searchString) ||
                                     s.MOTA.Contains(searchString));
            }

            ViewBag.TotalCost = list.Select(x => x.CHIPHI).DefaultIfEmpty(0).Sum();

            list = list.OrderByDescending(s => s.MAPS).ThenBy(s => s.MATB);
            int pageSize = 10;
            int pageNumber = (page ?? 1);

            return View(list.ToPagedList(pageNumber, pageSize));
        }

        public async Task<ActionResult> Details(string maps, string matb)
        {
            if (maps == null || matb == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var item = await db.CHITIETPHIEUSUAs
                .Include(c => c.PHIEUSUA)
                .Include(c => c.THIETBI)
                .FirstOrDefaultAsync(x => x.MAPS.Trim() == maps.Trim() && x.MATB.Trim() == matb.Trim());

            if (item == null) return HttpNotFound();
            return View(item);
        }
        public ActionResult Create(string maPhieu)
        {
            ViewBag.MAPS = new SelectList(db.PHIEUSUAs, "MAPS", "MAPS", maPhieu);
            ViewBag.MATB = new SelectList(db.THIETBIs, "MATB", "MADONGTB");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "MAPS,MATB,NGAYNHANTHUANH,MOTA,CHIPHI")] CHITIETPHIEUSUA model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.CHITIETPHIEUSUAs.Add(model);
                    await db.SaveChangesAsync();

                    await SyncTotalCost(model.MAPS);

                    TempData["Success"] = "Đã thêm thiết bị thành công!";
                    return RedirectToAction("Index", new { maPhieu = model.MAPS.Trim() });
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Lỗi: Thiết bị này đã có trong phiếu hoặc dữ liệu không hợp lệ.");
                }
            }
            ViewBag.MAPS = new SelectList(db.PHIEUSUAs, "MAPS", "MAPS", model.MAPS);
            ViewBag.MATB = new SelectList(db.THIETBIs, "MATB", "MADONGTB", model.MATB);
            return View(model);
        }

        public async Task<ActionResult> Edit(string maps, string matb)
        {
            if (maps == null || matb == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var item = await db.CHITIETPHIEUSUAs
                .FirstOrDefaultAsync(x => x.MAPS.Trim() == maps.Trim() && x.MATB.Trim() == matb.Trim());

            if (item == null) return HttpNotFound();

            ViewBag.MAPS = new SelectList(db.PHIEUSUAs, "MAPS", "MAPS", item.MAPS);
            ViewBag.MATB = new SelectList(db.THIETBIs, "MATB", "MADONGTB", item.MATB);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "MAPS,MATB,NGAYNHANTHUANH,MOTA,CHIPHI")] CHITIETPHIEUSUA model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                await db.SaveChangesAsync();

                await SyncTotalCost(model.MAPS);

                TempData["Success"] = "Cập nhật thành công!";
                return RedirectToAction("Index", new { maPhieu = model.MAPS.Trim() });
            }
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string maps, string matb)
        {
            var item = await db.CHITIETPHIEUSUAs
                .FirstOrDefaultAsync(x => x.MAPS.Trim() == maps.Trim() && x.MATB.Trim() == matb.Trim());

            if (item != null)
            {
                string mapsId = item.MAPS.Trim();
                db.CHITIETPHIEUSUAs.Remove(item);
                await db.SaveChangesAsync();

                await SyncTotalCost(mapsId);

                TempData["Success"] = "Đã xóa mục bảo trì!";
                return RedirectToAction("Index", new { maPhieu = mapsId });
            }
            return RedirectToAction("Index");
        }
        private async Task SyncTotalCost(string mapsId)
        {
            if (string.IsNullOrEmpty(mapsId)) return;
            string cleanId = mapsId.Trim();
            var phieuSua = await db.PHIEUSUAs.FirstOrDefaultAsync(x => x.MAPS.Trim() == cleanId);

            if (phieuSua != null)
            {
                decimal total = await db.CHITIETPHIEUSUAs
                    .Where(x => x.MAPS.Trim() == cleanId)
                    .Select(x => (decimal?)x.CHIPHI)
                    .SumAsync() ?? 0;

                phieuSua.TONGCHIPHI = total;
                db.Entry(phieuSua).State = EntityState.Modified;
                await db.SaveChangesAsync();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}