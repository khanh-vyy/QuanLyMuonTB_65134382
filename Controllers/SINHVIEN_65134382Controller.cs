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
using PagedList;
using QuanLyMuonTB_65134382.Data;
using QuanLyMuonTB_65134382.Models;

namespace QuanLyMuonTB_65134382.Controllers
{
    public class SINHVIEN_65134382Controller : Controller
    {
        private ToolDbContext db = new ToolDbContext();

       

        
        public async Task<ActionResult> Index(int? page, string searchString, string currentFilter)
        {
            if (Session["UserRole"]?.ToString() != "1")
                return RedirectToAction("Login", "Account_65134382");

            if (searchString != null) page = 1;
            else searchString = currentFilter;

            ViewBag.CurrentFilter = searchString;

            int pageSize = 10;
            int pageNumber = page ?? 1;

            var query = db.SINHVIENs.Include(s => s.KHOA).Include(s => s.NGANH).AsNoTracking();

            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.Trim();
                query = query.Where(s => s.TENSV.Contains(searchString) || s.MASV.Contains(searchString));
            }

            var result = await query.OrderBy(s => s.MASV).ToListAsync();
            return View(result.ToPagedList(pageNumber, pageSize));
        }

        public ActionResult Create()
        {
            if (Session["UserRole"]?.ToString() != "1") return RedirectToAction("Login", "Account_65134382");
            ViewBag.MAKHOA = new SelectList(db.KHOAs, "MAKHOA", "TENKHOA");
            ViewBag.MANGANH = new SelectList(db.NGANHs, "MANGANH", "TENNGANH");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(SINHVIEN sINHVIEN, HttpPostedFileBase uploadAnh)
        {
            if (db.SINHVIENs.Any(x => x.MASV.Trim() == sINHVIEN.MASV.Trim()))
                ModelState.AddModelError("MASV", "Mã sinh viên này đã tồn tại!");

            if (ModelState.IsValid)
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        sINHVIEN.MASV = sINHVIEN.MASV.Trim();

                        if (uploadAnh != null && uploadAnh.ContentLength > 0)
                        {
                            string fileName = "SV_" + sINHVIEN.MASV + Path.GetExtension(uploadAnh.FileName);
                            uploadAnh.SaveAs(Path.Combine(Server.MapPath("~/Images/"), fileName));
                            sINHVIEN.HINHANH = fileName;
                        }
                        else sINHVIEN.HINHANH = "no_avatar.jpg";

                        db.SINHVIENs.Add(sINHVIEN);

                        if (!db.TAIKHOANs.Any(t => t.TENDANGNHAP.Trim() == sINHVIEN.MASV))
                        {
                            db.TAIKHOANs.Add(new TAIKHOAN
                            {
                                TENDANGNHAP = sINHVIEN.MASV,
                                MATKHAU = sINHVIEN.NGAYSINH.Value.ToString("ddMMyyyy"),
                                LOAITK = 2, 
                                MASV = sINHVIEN.MASV
                            });
                        }

                        await db.SaveChangesAsync();
                        transaction.Commit();
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", "Lỗi: " + ex.Message);
                    }
                }
            }
            ViewBag.MAKHOA = new SelectList(db.KHOAs, "MAKHOA", "TENKHOA", sINHVIEN.MAKHOA);
            ViewBag.MANGANH = new SelectList(db.NGANHs, "MANGANH", "TENNGANH", sINHVIEN.MANGANH);
            return View(sINHVIEN);
        }

        public async Task<ActionResult> Edit(string id)
        {
            if (Session["UserRole"]?.ToString() != "1") return RedirectToAction("Login", "Account_65134382");
            var sv = await db.SINHVIENs.FindAsync(id.Trim());
            if (sv == null) return HttpNotFound();
            ViewBag.MAKHOA = new SelectList(db.KHOAs, "MAKHOA", "TENKHOA", sv.MAKHOA);
            ViewBag.MANGANH = new SelectList(db.NGANHs, "MANGANH", "TENNGANH", sv.MANGANH);
            return View(sv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(SINHVIEN sv, HttpPostedFileBase uploadAnh)
        {
            if (ModelState.IsValid)
            {
                var dbSv = await db.SINHVIENs.FindAsync(sv.MASV.Trim());
                if (uploadAnh != null && uploadAnh.ContentLength > 0)
                {
                    if (dbSv.HINHANH != "no_avatar.jpg")
                    {
                        string oldPath = Path.Combine(Server.MapPath("~/Images/"), dbSv.HINHANH);
                        if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                    }
                    string fileName = "SV_" + sv.MASV.Trim() + Path.GetExtension(uploadAnh.FileName);
                    uploadAnh.SaveAs(Path.Combine(Server.MapPath("~/Images/"), fileName));
                    sv.HINHANH = fileName;
                }
                else sv.HINHANH = dbSv.HINHANH;

                db.Entry(dbSv).CurrentValues.SetValues(sv);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(sv);
        }

        // GET: SINHVIEN_65134382/Delete/5
        public async Task<ActionResult> Delete(string id)
        {
            if (Session["UserRole"]?.ToString() != "1") return RedirectToAction("Login", "Account_65134382");
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var sv = await db.SINHVIENs.Include(s => s.KHOA).Include(s => s.NGANH)
                                       .FirstOrDefaultAsync(x => x.MASV.Trim() == id.Trim());
            if (sv == null) return HttpNotFound();

            return View(sv);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            if (Session["UserRole"]?.ToString() != "1") return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            var sv = await db.SINHVIENs.FindAsync(id.Trim());
            if (sv != null)
            {
                var acc = await db.TAIKHOANs.FirstOrDefaultAsync(t => t.MASV.Trim() == id.Trim());
                if (acc != null) db.TAIKHOANs.Remove(acc);
                if (sv.HINHANH != "no_avatar.jpg")
                {
                    string path = Path.Combine(Server.MapPath("~/Images/"), sv.HINHANH);
                    if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                }
                db.SINHVIENs.Remove(sv);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        


        public async Task<ActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            if (Session["UserRole"]?.ToString() == "2" && Session["MaSV"]?.ToString() != id.Trim())
                return RedirectToAction("Login", "Account_65134382");

            var sv = await db.SINHVIENs.Include(s => s.KHOA).Include(s => s.NGANH)
                             .FirstOrDefaultAsync(x => x.MASV.Trim() == id.Trim());
            if (sv == null) return HttpNotFound();
            return View(sv);
        }


        public ActionResult LichSuMuon()
        {
            string maSV = Session["MaSV"]?.ToString();           
            var listPhieu = db.PHIEUMUONs.Where(p => p.MASV == maSV).OrderByDescending(p => p.NGAYLAP).ToList();
            return View(listPhieu);
        }
        public ActionResult ThongBao()
        {
            string maSV = Session["MaSV"]?.ToString();
            if (string.IsNullOrEmpty(maSV)) return RedirectToAction("Login", "Account_65134382");

            var thongBao = db.CHITIETPHIEUMUONs
                             .Include(c => c.PHIEUMUON)
                             .Include(c => c.THIETBI)
                             .Where(c => c.PHIEUMUON.MASV.Trim() == maSV.Trim() && c.NGAYTRA == null)
                             .ToList();

            return View(thongBao);
        }

    

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}