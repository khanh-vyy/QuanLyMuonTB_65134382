using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web.Mvc;
using QuanLyMuonTB_65134382.Data;
using QuanLyMuonTB_65134382.Models;
using PagedList;

namespace QuanLyMuonTB_65134382.Controllers
{
    public class TAIKHOAN_65134382Controller : Controller
    {
        private ToolDbContext db = new ToolDbContext();

        private void PrepareViewBags(TAIKHOAN tAIKHOAN = null)
        {
            ViewBag.MANV = new SelectList(db.NHANVIENs.OrderBy(n => n.TENNV), "MANV", "TENNV", tAIKHOAN?.MANV);
            ViewBag.MASV = new SelectList(db.SINHVIENs.OrderBy(s => s.TENSV), "MASV", "TENSV", tAIKHOAN?.MASV);

            var loaiTkList = new List<SelectListItem>
            {
                new SelectListItem { Text = "Quản trị viên (Admin)", Value = "1" },
                new SelectListItem { Text = "Nhân viên", Value = "2" },
                new SelectListItem { Text = "Sinh viên", Value = "3" }
            };
            ViewBag.LOAITK_List = new SelectList(loaiTkList, "Value", "Text", tAIKHOAN?.LOAITK);
        }

        public async Task<ActionResult> Index(string searchString, int? page)
        {
            var taikhoans = db.TAIKHOANs.Include(t => t.NHANVIEN).Include(t => t.SINHVIEN).AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.Trim().ToLower();

                int loaiSearch = 0;
                bool isNumeric = int.TryParse(searchString, out loaiSearch);

                taikhoans = taikhoans.Where(t => t.TENDANGNHAP.ToLower().Contains(searchString)
                                        || (t.NHANVIEN != null && t.NHANVIEN.TENNV.ToLower().Contains(searchString))
                                        || (t.SINHVIEN != null && t.SINHVIEN.TENSV.ToLower().Contains(searchString))
                                        || (isNumeric && t.LOAITK == loaiSearch));

                ViewBag.CurrentSearch = searchString;
            }

            taikhoans = taikhoans.OrderBy(t => t.TENDANGNHAP);
            int pageSize = 10;
            int pageNumber = (page ?? 1);

            return View(taikhoans.ToPagedList(pageNumber, pageSize));
        }

        public async Task<ActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var tAIKHOAN = await db.TAIKHOANs.Include(t => t.NHANVIEN).Include(t => t.SINHVIEN)
                                             .AsNoTracking()
                                             .FirstOrDefaultAsync(t => t.TENDANGNHAP == id);

            if (tAIKHOAN == null) return HttpNotFound();
            return View(tAIKHOAN);
        }

        public ActionResult Create()
        {
            PrepareViewBags();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "TENDANGNHAP,MATKHAU,LOAITK,MASV,MANV")] TAIKHOAN tAIKHOAN)
        {
            if (ModelState.IsValid)
            {
                var exists = await db.TAIKHOANs.AnyAsync(t => t.TENDANGNHAP == tAIKHOAN.TENDANGNHAP);
                if (exists)
                {
                    ModelState.AddModelError("TENDANGNHAP", "Tên đăng nhập này đã tồn tại trong hệ thống.");
                }
                else
                {
                    db.TAIKHOANs.Add(tAIKHOAN);
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Cấp tài khoản mới thành công!";
                    return RedirectToAction("Index");
                }
            }

            PrepareViewBags(tAIKHOAN);
            return View(tAIKHOAN);
        }

        public async Task<ActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            TAIKHOAN tAIKHOAN = await db.TAIKHOANs.FindAsync(id);
            if (tAIKHOAN == null) return HttpNotFound();

            tAIKHOAN.MATKHAU = ""; 
            PrepareViewBags(tAIKHOAN);
            return View(tAIKHOAN);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "TENDANGNHAP,MATKHAU,LOAITK,MASV,MANV")] TAIKHOAN tAIKHOAN)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(tAIKHOAN.MATKHAU))
                {
                    db.Entry(tAIKHOAN).State = EntityState.Modified;
                    db.Entry(tAIKHOAN).Property(x => x.MATKHAU).IsModified = false;
                }
                else
                {
                    db.Entry(tAIKHOAN).State = EntityState.Modified;
                }

                await db.SaveChangesAsync();
                TempData["Success"] = "Cập nhật tài khoản thành công!";
                return RedirectToAction("Index");
            }

            PrepareViewBags(tAIKHOAN);
            return View(tAIKHOAN);
        }

        public async Task<ActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            TAIKHOAN tAIKHOAN = await db.TAIKHOANs.Include(t => t.NHANVIEN).Include(t => t.SINHVIEN)
                                                 .AsNoTracking()
                                                 .FirstOrDefaultAsync(t => t.TENDANGNHAP == id);

            if (tAIKHOAN == null) return HttpNotFound();
            return View(tAIKHOAN);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            if (id == Session["UserAccount"]?.ToString())
            {
                TempData["Error"] = "Bạn không thể xóa tài khoản của chính mình!";
                return RedirectToAction("Index");
            }

            TAIKHOAN tAIKHOAN = await db.TAIKHOANs.FindAsync(id);
            if (tAIKHOAN != null)
            {
                db.TAIKHOANs.Remove(tAIKHOAN);
                await db.SaveChangesAsync();
                TempData["Success"] = "Xóa tài khoản thành công!";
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