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
    public class THIETBI_65134382Controller : Controller
    {
        private ToolDbContext db = new ToolDbContext();

        private List<SelectListItem> GetTrangThaiList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Sẵn sàng", Value = "Sẵn sàng" },
                new SelectListItem { Text = "Đang mượn", Value = "Đang mượn" }
            };
        }

        public async Task<ActionResult> Index(string searchString, string maPhong, string trangThai, int? page)
        {
            var devicesQuery = db.THIETBIs.Include(t => t.DONGTHIETBI).Include(t => t.PHONG).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.Trim();
                devicesQuery = devicesQuery.Where(s => s.DONGTHIETBI.TENDONGTB.Contains(searchString) || s.SERI.Contains(searchString));
            }
            if (!string.IsNullOrEmpty(maPhong))
            {
                devicesQuery = devicesQuery.Where(x => x.MAP == maPhong);
            }
            if (!string.IsNullOrEmpty(trangThai))
            {
                devicesQuery = devicesQuery.Where(x => x.TRANGTHAI == trangThai);
            }
            var phongs = await db.PHONGs.ToListAsync();
            ViewBag.maPhong = new SelectList(phongs, "MAP", "TENPHONG", maPhong);
            ViewBag.trangThaiList = GetTrangThaiList();
            int pageSize = 10;
            int pageNumber = (page ?? 1);
            var resultList = await devicesQuery.OrderBy(x => x.MATB).ToListAsync();

            return View(resultList.ToPagedList(pageNumber, pageSize));
        }

        public async Task<ActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            string cleanId = id.Trim();
            var tHIETBI = await db.THIETBIs
                .Include(t => t.PHONG)
                .Include(t => t.DONGTHIETBI)
                .FirstOrDefaultAsync(t => t.MATB.Trim() == cleanId);

            if (tHIETBI == null) return HttpNotFound();
            return View(tHIETBI);
        }

        public ActionResult Create()
        {
            ViewBag.MADONGTB = new SelectList(db.DONGTHIETBIs, "MADONGTB", "TENDONGTB");
            ViewBag.MAP = new SelectList(db.PHONGs, "MAP", "TENPHONG");
            ViewBag.TRANGTHAI = GetTrangThaiList();
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "MATB,SERI,MAP,MADONGTB,TRANGTHAI,NGAYNHAP")] THIETBI tHIETBI, HttpPostedFileBase uploadAnh)
        {
            if (ModelState.IsValid)
            {
                tHIETBI.MATB = tHIETBI.MATB.Trim();
                if (uploadAnh != null && uploadAnh.ContentLength > 0)
                {
                    string fileName = tHIETBI.MATB + Path.GetExtension(uploadAnh.FileName);
                    string path = Path.Combine(Server.MapPath("~/Images/"), fileName);
                    uploadAnh.SaveAs(path);
                    tHIETBI.HINHANH = fileName;
                }

                db.THIETBIs.Add(tHIETBI);
                await db.SaveChangesAsync(); 
                return RedirectToAction("Index");
            }

            ViewBag.MADONGTB = new SelectList(db.DONGTHIETBIs, "MADONGTB", "TENDONGTB", tHIETBI.MADONGTB);
            ViewBag.MAP = new SelectList(db.PHONGs, "MAP", "TENPHONG", tHIETBI.MAP);
            ViewBag.TRANGTHAI = GetTrangThaiList();
            return View(tHIETBI);
        }

        public async Task<ActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            string cleanId = id.Trim();
            var tHIETBI = await db.THIETBIs.FirstOrDefaultAsync(t => t.MATB.Trim() == cleanId);

            if (tHIETBI == null) return HttpNotFound();

            ViewBag.MADONGTB = new SelectList(db.DONGTHIETBIs, "MADONGTB", "TENDONGTB", tHIETBI.MADONGTB);
            ViewBag.MAP = new SelectList(db.PHONGs, "MAP", "TENPHONG", tHIETBI.MAP);
            ViewBag.TRANGTHAI = new SelectList(GetTrangThaiList(), "Value", "Text", tHIETBI.TRANGTHAI.Trim());
            return View(tHIETBI);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "MATB,SERI,MAP,MADONGTB,TRANGTHAI,NGAYNHAP,HINHANH")] THIETBI tHIETBI, HttpPostedFileBase uploadAnh)
        {
            if (ModelState.IsValid)
            {
                if (uploadAnh != null && uploadAnh.ContentLength > 0)
                {
                    string fileName = tHIETBI.MATB.Trim() + Path.GetExtension(uploadAnh.FileName);
                    string path = Path.Combine(Server.MapPath("~/Images/"), fileName);
                    uploadAnh.SaveAs(path);
                    tHIETBI.HINHANH = fileName;
                }

                db.Entry(tHIETBI).State = EntityState.Modified;
                await db.SaveChangesAsync(); 
                return RedirectToAction("Index");
            }

            ViewBag.MADONGTB = new SelectList(db.DONGTHIETBIs, "MADONGTB", "TENDONGTB", tHIETBI.MADONGTB);
            ViewBag.MAP = new SelectList(db.PHONGs, "MAP", "TENPHONG", tHIETBI.MAP);
            ViewBag.TRANGTHAI = new SelectList(GetTrangThaiList(), "Value", "Text", tHIETBI.TRANGTHAI);
            return View(tHIETBI);
        }

        public async Task<ActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            string cleanId = id.Trim();
            var tHIETBI = await db.THIETBIs
                .Include(t => t.PHONG)
                .Include(t => t.DONGTHIETBI)
                .FirstOrDefaultAsync(t => t.MATB.Trim() == cleanId);

            if (tHIETBI == null) return HttpNotFound();
            return View(tHIETBI);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");

            try
            {
                string cleanId = id.Trim();
                var tHIETBI = await db.THIETBIs.FirstOrDefaultAsync(t => t.MATB.Trim() == cleanId);

                if (tHIETBI != null)
                {
                    if (!string.IsNullOrEmpty(tHIETBI.HINHANH))
                    {
                        string fullPath = Request.MapPath("~/Images/" + tHIETBI.HINHANH);
                        if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
                    }
                    db.THIETBIs.Remove(tHIETBI);
                    await db.SaveChangesAsync(); // Dùng await để xóa
                }
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                TempData["Error"] = "Không thể xóa thiết bị này vì đã có dữ liệu liên quan.";
                return RedirectToAction("Delete", new { id = id.Trim() });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}