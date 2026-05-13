using PagedList;
using QuanLyMuonTB_65134382.Data;
using QuanLyMuonTB_65134382.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace QuanLyMuonTB_65134382.Controllers
{
    public class PHIEUSUA_65134382Controller : Controller
    {
        private ToolDbContext db = new ToolDbContext();

        public ActionResult Index(int? page, string status, string searchString)
        {
            if (Session["UserRole"] == null) return RedirectToAction("Login", "Account_65134382");

            var query = db.PHIEUSUAs
                .Include(p => p.NHANVIEN)
                .Include(p => p.CHITIETPHIEUSUAs.Select(ct => ct.THIETBI.DONGTHIETBI))
                .AsQueryable();

            if (!string.IsNullOrEmpty(status)) query = query.Where(p => p.TRANGTHAI == status);
            if (!string.IsNullOrEmpty(searchString)) query = query.Where(p => p.MAPS.Contains(searchString));

            return View(query.OrderByDescending(p => p.TRANGTHAI == "Chờ sửa")
                             .ThenByDescending(p => p.TRANGTHAI == "Đang sửa")
                             .ThenByDescending(p => p.MAPS)
                             .ToPagedList(page ?? 1, 10));
        }

        public async Task<ActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            string cleanId = id.Trim();

            var phieuSua = await db.PHIEUSUAs
                .Include(p => p.NHANVIEN)
                .Include(p => p.CHITIETPHIEUSUAs.Select(ct => ct.THIETBI.DONGTHIETBI))
                .Include(p => p.CHITIETPHIEUSUAs.Select(ct => ct.THIETBI.PHONG))
                .FirstOrDefaultAsync(p => p.MAPS.Trim() == cleanId);

            if (phieuSua == null) return HttpNotFound("Không tìm thấy phiếu sửa: " + id);

            return View(phieuSua);
        }

        public ActionResult Create()
        {
            if (Session["UserRole"] == null) return RedirectToAction("Login", "Account_65134382");

            var lastPhieu = db.PHIEUSUAs.OrderByDescending(x => x.MAPS).FirstOrDefault();
            string newMa = "PS001";
            if (lastPhieu != null && lastPhieu.MAPS.Length > 2)
            {
                int num = int.Parse(lastPhieu.MAPS.Substring(2)) + 1;
                newMa = "PS" + num.ToString("D3");
            }
            ViewBag.AutoMAPS = newMa;

            var listTB = db.THIETBIs
                .Where(t => t.TRANGTHAI != "Đang mượn" && t.TRANGTHAI != "Đang sửa")
                .Select(t => new {
                    MATB = t.MATB,
                    HienThi = t.MATB + " - " + t.DONGTHIETBI.TENDONGTB
                }).ToList();

            ViewBag.MATB = new SelectList(listTB, "MATB", "HienThi");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(PHIEUSUA phieuSua, string MATB, string MOTA)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        phieuSua.TRANGTHAI = "Chờ sửa";
                        phieuSua.NGAYLAP = DateTime.Now;
                        phieuSua.TONGCHIPHI = 0;

                        if (Session["MaNV"] != null) phieuSua.MANV = Session["MaNV"].ToString();

                        db.PHIEUSUAs.Add(phieuSua);

                        CHITIETPHIEUSUA ct = new CHITIETPHIEUSUA
                        {
                            MAPS = phieuSua.MAPS,
                            MATB = MATB,
                            MOTA = MOTA,
                            CHIPHI = 0
                        };
                        db.CHITIETPHIEUSUAs.Add(ct);

                        var thietBi = await db.THIETBIs.FindAsync(MATB);
                        if (thietBi != null)
                        {
                            thietBi.TRANGTHAI = "Đang bảo trì";
                            db.Entry(thietBi).State = EntityState.Modified;
                        }

                        await db.SaveChangesAsync();
                        transaction.Commit();
                        TempData["Success"] = "Đã lập phiếu sửa chữa thành công!";
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", "Lỗi hệ thống: " + ex.Message);
                    }
                }
            }
            return View(phieuSua);
        }

        [HttpPost]
        public async Task<ActionResult> BatDauSua(string id)
        {
            string role = Session["UserRole"]?.ToString();
            if (role != "1" && role != "2") return Json(new { success = false, message = "Không có quyền thực hiện!" });

            var ps = await db.PHIEUSUAs.FindAsync(id);
            if (ps != null && ps.TRANGTHAI == "Chờ sửa")
            {
                ps.TRANGTHAI = "Đang sửa";

                var ct = await db.CHITIETPHIEUSUAs.FirstOrDefaultAsync(x => x.MAPS == id);
                if (ct != null)
                {
                    var tb = await db.THIETBIs.FindAsync(ct.MATB);
                    if (tb != null) tb.TRANGTHAI = "Đang sửa";
                }
                await db.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false, message = "Trạng thái phiếu không hợp lệ để bắt đầu." });
        }

        [HttpPost]
        public async Task<ActionResult> HoanThanhSua(string id, decimal chiPhi, string ketQua)
        {
            var ps = await db.PHIEUSUAs.FindAsync(id);
            var ct = await db.CHITIETPHIEUSUAs.FirstOrDefaultAsync(x => x.MAPS == id);
            if (ps == null || ct == null) return Json(new { success = false, message = "Không tìm thấy dữ liệu phiếu." });

            try
            {
                ps.NGAYSUA = DateTime.Now;
                ps.TONGCHIPHI = chiPhi;
                ct.CHIPHI = chiPhi;

                var tb = await db.THIETBIs.FindAsync(ct.MATB);
                if (tb != null)
                {
                    if (ketQua == "fixed")
                    {
                        ps.TRANGTHAI = "Đã xong";
                        tb.TRANGTHAI = "Sẵn sàng"; 
                    }
                    else
                    {
                        ps.TRANGTHAI = "Đã hủy";
                        tb.TRANGTHAI = "Thanh lý"; 
                    }
                }

                await db.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
        }

        [HttpPost]
        public async Task<ActionResult> Delete(string id)
        {
            string role = Session["UserRole"]?.ToString();
            if (role != "1") return Json(new { success = false, message = "Chỉ Quản trị viên mới được xóa phiếu!" });

            var phieu = await db.PHIEUSUAs.FindAsync(id);
            if (phieu != null)
            {
                var chiTiets = db.CHITIETPHIEUSUAs.Where(ct => ct.MAPS == id).ToList();
                foreach (var ct in chiTiets)
                {
                    var tb = db.THIETBIs.Find(ct.MATB);
                    if (tb != null && (tb.TRANGTHAI == "Đang sửa" || tb.TRANGTHAI == "Đang bảo trì"))
                        tb.TRANGTHAI = "Sẵn sàng";
                }
                db.CHITIETPHIEUSUAs.RemoveRange(chiTiets);
                db.PHIEUSUAs.Remove(phieu);
                await db.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false, message = "Phiếu không tồn tại." });
        }
        [HttpGet]
        public async Task<ActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var phieuSua = await db.PHIEUSUAs.FindAsync(id.Trim());
            if (phieuSua == null) return HttpNotFound();

            if (phieuSua.TRANGTHAI == "Đã xong" || phieuSua.TRANGTHAI == "Đã hủy")
            {
                TempData["Error"] = "Không thể chỉnh sửa phiếu đã hoàn tất hoặc đã hủy.";
                return RedirectToAction("Index");
            }

            return View(phieuSua);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "MAPS,NGAYLAP,NGAYSUA,TONGCHIPHI,TRANGTHAI,MANV")] PHIEUSUA phieuSua)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Entry(phieuSua).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Cập nhật thông tin phiếu sửa chữa thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi cập nhật: " + ex.Message);
                }
            }
            return View(phieuSua);
        }
    }
}