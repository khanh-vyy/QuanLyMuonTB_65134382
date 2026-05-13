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
using QuanLyMuonTB_65134382.Models;

namespace QuanLyMuonTB_65134382.Controllers
{
    public class NHANVIEN_65134382Controller : Controller
    {
        private QuanLyMuonTBEntities db = new QuanLyMuonTBEntities();

        public async Task<ActionResult> Index(int? page, string searchString)
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "1")
                return RedirectToAction("Login", "Account_65134382");

            ViewBag.CurrentFilter = searchString;
            int pageSize = 10;
            int pageNumber = page ?? 1;

            var query = db.NHANVIENs.Include(n => n.TAIKHOANs).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.Trim();
                query = query.Where(x => x.MANV.Contains(searchString) || x.TENNV.Contains(searchString));
            }

            var result = await query.OrderBy(x => x.MANV).ToListAsync();
            return View(result.ToPagedList(pageNumber, pageSize));
        }

        public async Task<ActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var nv = await db.NHANVIENs.FirstOrDefaultAsync(x => x.MANV.Trim() == id.Trim());

            if (nv == null) return HttpNotFound();
            return View(nv);
        }

        public ActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(NHANVIEN nv, HttpPostedFileBase uploadAnh)
        {
            if (db.NHANVIENs.Any(x => x.MANV.Trim() == nv.MANV.Trim()))
                ModelState.AddModelError("MANV", "Mã nhân viên đã tồn tại!");

            if (ModelState.IsValid)
            {
                using (var tran = db.Database.BeginTransaction())
                {
                    try
                    {
                        nv.MANV = nv.MANV.Trim();
                        if (uploadAnh != null && uploadAnh.ContentLength > 0)
                        {
                            string fileName = "NV_" + nv.MANV + "_" + DateTime.Now.Ticks + Path.GetExtension(uploadAnh.FileName);
                            uploadAnh.SaveAs(Path.Combine(Server.MapPath("~/Images/"), fileName));
                            nv.HINHANH = fileName;
                        }
                        else nv.HINHANH = "no_avatar.jpg";

                        db.NHANVIENs.Add(nv);

                        db.TAIKHOANs.Add(new TAIKHOAN
                        {
                            MANV = nv.MANV,
                            TENDANGNHAP = nv.MANV,
                            MATKHAU = "123456",
                            LOAITK = 1
                        });

                        await db.SaveChangesAsync();
                        tran.Commit();
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        ModelState.AddModelError("", "Lỗi: " + ex.Message);
                    }
                }
            }
            return View(nv);
        }

        public async Task<ActionResult> Update(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var nv = await db.NHANVIENs.FirstOrDefaultAsync(x => x.MANV.Trim() == id.Trim());
            if (nv == null) return HttpNotFound();
            return View(nv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Update(NHANVIEN nv, HttpPostedFileBase uploadAnh)
        {
            if (ModelState.IsValid)
            {
                using (var tran = db.Database.BeginTransaction())
                {
                    try
                    {
                        var existingNv = await db.NHANVIENs.FirstOrDefaultAsync(x => x.MANV.Trim() == nv.MANV.Trim());
                        if (existingNv == null) return HttpNotFound();

                        existingNv.TENNV = nv.TENNV;
                        existingNv.SDT = nv.SDT;
                        existingNv.EMAIL = nv.EMAIL;
                        existingNv.NGAYSINH = nv.NGAYSINH;
                        existingNv.GIOITINH = nv.GIOITINH;
                        existingNv.DIACHI = nv.DIACHI;

                        if (uploadAnh != null && uploadAnh.ContentLength > 0)
                        {
                            if (!string.IsNullOrEmpty(existingNv.HINHANH) && existingNv.HINHANH != "no_avatar.jpg")
                            {
                                string oldPath = Path.Combine(Server.MapPath("~/Images/"), existingNv.HINHANH);
                                if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                            }
                            string fileName = "NV_" + nv.MANV.Trim() + "_" + DateTime.Now.Ticks + Path.GetExtension(uploadAnh.FileName);
                            uploadAnh.SaveAs(Path.Combine(Server.MapPath("~/Images/"), fileName));
                            existingNv.HINHANH = fileName;
                        }

                        await db.SaveChangesAsync();
                        tran.Commit();
                        TempData["Message"] = "Cập nhật thành công!";
                        return RedirectToAction("Index"); 
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        ModelState.AddModelError("", "Lỗi: " + ex.Message);
                    }
                }
            }
            return View(nv);
        }


        public async Task<ActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var nv = await db.NHANVIENs.FirstOrDefaultAsync(x => x.MANV.Trim() == id.Trim());
            if (nv == null) return HttpNotFound();
            return View(nv);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            var nv = await db.NHANVIENs.FirstOrDefaultAsync(x => x.MANV.Trim() == id.Trim());
            if (nv == null) return RedirectToAction("Index");

            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    if (nv.HINHANH != "no_avatar.jpg")
                    {
                        string path = Path.Combine(Server.MapPath("~/Images/"), nv.HINHANH);
                        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                    }
                    var acc = await db.TAIKHOANs.FirstOrDefaultAsync(t => t.MANV.Trim() == id.Trim());
                    if (acc != null) db.TAIKHOANs.Remove(acc);
                    db.NHANVIENs.Remove(nv);

                    await db.SaveChangesAsync();
                    tran.Commit();
                    TempData["Message"] = "Xóa thành công!";
                }
                catch (Exception)
                {
                    tran.Rollback();
                    TempData["Error"] = "Lỗi: Ràng buộc dữ liệu liên quan!";
                }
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