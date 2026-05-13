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
    public class PHIEUMUON_65134382Controller : Controller
    {
        private ToolDbContext db = new ToolDbContext();

        public ActionResult Index(string searchString, string trangThai, DateTime? tuNgay, DateTime? denNgay, int? page)
        {
            var query = db.PHIEUMUONs.Include(p => p.SINHVIEN).AsQueryable();

            string role = Session["UserRole"]?.ToString();
            if (role == "3")
            {
                string maSV = Session["MaSV"]?.ToString();
                query = query.Where(p => p.MASV.Trim() == maSV.Trim());
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(p => p.MAPM.Contains(searchString) || p.MASV.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(trangThai))
            {
                query = query.Where(p => p.TRANGTHAI == trangThai);
            }

            if (tuNgay.HasValue) query = query.Where(p => p.NGAYMUON >= tuNgay.Value);
            if (denNgay.HasValue) query = query.Where(p => p.NGAYMUON <= denNgay.Value);

            return View(query.OrderByDescending(p => p.MAPM).ToPagedList(page ?? 1, 10));
        }

        [HttpGet]
        public async Task<ActionResult> SinhVienCreate(string maTB)
        {
            if (Session["MaSV"] == null) return RedirectToAction("Login", "Account_65134382");
            if (string.IsNullOrEmpty(maTB)) return RedirectToAction("Index", "THIETBI_65134382");

            var thietBi = await db.THIETBIs.Include(t => t.DONGTHIETBI).Include(t => t.PHONG)
                                           .FirstOrDefaultAsync(t => t.MATB.Trim() == maTB.Trim());
            if (thietBi == null) return HttpNotFound();

            ViewBag.ThietBiChiTiet = thietBi;
            var lastPM = db.PHIEUMUONs.OrderByDescending(p => p.MAPM).FirstOrDefault();
            ViewBag.AutoMAPM = lastPM != null ? "PM" + (int.Parse(lastPM.MAPM.Substring(2)) + 1).ToString("D3") : "PM001";

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SinhVienCreate([Bind(Include = "NGAYMUON,LYDOMUON")] PHIEUMUON phieuMuon, string MATB)
        {
            if (Session["MaSV"] == null) return RedirectToAction("Login", "Account_65134382");

            if (ModelState.IsValid)
            {
                try
                {
                    var lastPM = db.PHIEUMUONs.OrderByDescending(p => p.MAPM).FirstOrDefault();
                    string newMAPM = lastPM != null ? "PM" + (int.Parse(lastPM.MAPM.Substring(2)) + 1).ToString("D3") : "PM001";

                    phieuMuon.MAPM = newMAPM;
                    phieuMuon.MASV = Session["MaSV"].ToString().Trim();
                    phieuMuon.TRANGTHAI = "Chờ duyệt";
                    phieuMuon.NGAYLAP = DateTime.Now;
                    phieuMuon.MANV = null;
                    db.PHIEUMUONs.Add(phieuMuon);
                    CHITIETPHIEUMUON ct = new CHITIETPHIEUMUON
                    {
                        MAPM = newMAPM,
                        MATB = MATB.Trim()
                    };
                    db.CHITIETPHIEUMUONs.Add(ct);
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Đã gửi yêu cầu mượn máy thành công!";
                    return RedirectToAction("Index", "THIETBI_65134382");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi hệ thống: " + ex.Message);
                }
            }
            var thietBi = db.THIETBIs.Include(t => t.DONGTHIETBI).Include(t => t.PHONG)                                   
                .FirstOrDefault(t => t.MATB.Trim() == MATB.Trim());
            ViewBag.ThietBiChiTiet = thietBi;
            return View(phieuMuon);
        }

        public async Task<ActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var phieuMuon = await db.PHIEUMUONs.FindAsync(id.Trim());
            if (phieuMuon == null) return HttpNotFound();

            ViewBag.MASV = new SelectList(db.SINHVIENs, "MASV", "TENSV", phieuMuon.MASV);
            ViewBag.MANV = new SelectList(db.NHANVIENs, "MANV", "TENNV", phieuMuon.MANV);

            var listTrangThai = new List<SelectListItem>
    {
        new SelectListItem { Text = "Chờ duyệt", Value = "Chờ duyệt" },
        new SelectListItem { Text = "Đang mượn", Value = "Đang mượn" },
        new SelectListItem { Text = "Đã trả", Value = "Đã trả" },
        new SelectListItem { Text = "Đã hủy", Value = "Đã hủy" }
    };
            ViewBag.TRANGTHAI = new SelectList(listTrangThai, "Value", "Text", phieuMuon.TRANGTHAI?.Trim());

            return View(phieuMuon);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "MAPM,NGAYMUON,NGAYLAP,MANV,MASV,TRANGTHAI,LYDOMUON,LYDOTUCHOI,LYDOHUY")] PHIEUMUON phieuMuon)
        {
            if (ModelState.IsValid)
            {
                db.Entry(phieuMuon).State = EntityState.Modified;
                var chiTiets = db.CHITIETPHIEUMUONs.Where(ct => ct.MAPM == phieuMuon.MAPM).ToList();
                foreach (var ct in chiTiets)
                {
                    var tb = db.THIETBIs.Find(ct.MATB);
                    if (tb != null)
                    {
                        if (phieuMuon.TRANGTHAI == "Đang mượn")
                            tb.TRANGTHAI = "Đang mượn";
                        else if (phieuMuon.TRANGTHAI == "Đã trả" || phieuMuon.TRANGTHAI == "Đã hủy")
                            tb.TRANGTHAI = "Sẵn sàng";
                    }
                }
                await db.SaveChangesAsync();
                TempData["Success"] = "Cập nhật phiếu mượn " + phieuMuon.MAPM + " thành công!";
                return RedirectToAction("Index");
            }
            ViewBag.MASV = new SelectList(db.SINHVIENs, "MASV", "TENSV", phieuMuon.MASV);
            ViewBag.MANV = new SelectList(db.NHANVIENs, "MANV", "TENNV", phieuMuon.MANV);
            var listTrangThai = new List<SelectListItem>
    {
        new SelectListItem { Text = "Chờ duyệt", Value = "Chờ duyệt" },
        new SelectListItem { Text = "Đang mượn", Value = "Đang mượn" },
        new SelectListItem { Text = "Đã trả", Value = "Đã trả" },
        new SelectListItem { Text = "Đã hủy", Value = "Đã hủy" }
    };
            ViewBag.TRANGTHAI = new SelectList(listTrangThai, "Value", "Text", phieuMuon.TRANGTHAI);

            return View(phieuMuon);
        }

        [HttpPost]
        public async Task<ActionResult> QuickApprove(string id)
        {
            if (Session["MaNV"] == null && Session["UserRole"]?.ToString() != "1")
                return Json(new { success = false, message = "Cần quyền Admin/NV!" });

            var phieu = await db.PHIEUMUONs.Include(p => p.CHITIETPHIEUMUONs).FirstOrDefaultAsync(p => p.MAPM.Trim() == id.Trim());

            if (phieu != null && phieu.TRANGTHAI.Trim() == "Chờ duyệt")
            {
                phieu.TRANGTHAI = "Đang mượn";

                if (Session["MaNV"] != null) phieu.MANV = Session["MaNV"].ToString();

                foreach (var ct in phieu.CHITIETPHIEUMUONs)
                {
                    var tb = db.THIETBIs.Find(ct.MATB);
                    if (tb != null) tb.TRANGTHAI = "Đang mượn";
                }
                await db.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        [HttpGet]
        public ActionResult GetThongTinPhieu(string id)
        {
            var pm = db.PHIEUMUONs.Find(id);
            if (pm == null) return HttpNotFound();

            return Json(new
            {
                maPM = pm.MAPM,
                tenSV = pm.SINHVIEN != null ? pm.SINHVIEN.TENSV : "Không rõ",
                mssv = pm.MASV,
                ngayMuon = pm.NGAYMUON.HasValue ? pm.NGAYMUON.Value.ToString("dd/MM/yyyy") : "---",
                trangThai = pm.TRANGTHAI
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetLyDo(string id)
        {
            var pm = db.PHIEUMUONs.Find(id);
            if (pm != null)
            {
                string noiDung = "";
                if (!string.IsNullOrEmpty(pm.LYDOTUCHOI))
                    noiDung = "⛔ <b>Admin từ chối:</b> " + pm.LYDOTUCHOI;
                else if (!string.IsNullOrEmpty(pm.LYDOHUY))
                    noiDung = "⚠️ <b>Sinh viên hủy:</b> " + pm.LYDOHUY;
                else
                    noiDung = "Không có lý do cụ thể.";

                return Content(noiDung);
            }
            return Content("Không tìm thấy dữ liệu.");
        }

        [HttpPost]
        public ActionResult HuyPhieu(string id, string lyDo)
        {
            var pm = db.PHIEUMUONs.Find(id);
            if (pm != null)
            {
                if (pm.TRANGTHAI != "Đã trả" && pm.TRANGTHAI != "Đã hủy")
                {
                    pm.TRANGTHAI = "Đã hủy";
                    string role = Session["UserRole"]?.ToString();
                    if (role == "1" || role == "2")
                    {
                        pm.LYDOTUCHOI = lyDo; 
                        pm.LYDOHUY = null;    
                    }
                    else
                    {
                        pm.LYDOHUY = lyDo;    
                        pm.LYDOTUCHOI = null; 
                    }

                    var chiTiets = db.CHITIETPHIEUMUONs.Where(ct => ct.MAPM == pm.MAPM).ToList();
                    foreach (var ct in chiTiets)
                    {
                        var tb = db.THIETBIs.Find(ct.MATB);
                        if (tb != null) tb.TRANGTHAI = "Sẵn sàng";
                    }

                    db.Entry(pm).State = EntityState.Modified;
                    db.SaveChanges();
                    return Json(new { success = true, message = "Đã hủy phiếu thành công!" });
                }
                else
                {
                    return Json(new { success = false, message = "Phiếu này đã hoàn tất, không thể hủy!" });
                }
            }
            return Json(new { success = false, message = "Không tìm thấy phiếu!" });
        }

        public async Task<ActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");
            string cleanId = id.Trim();

            var phieu = await db.PHIEUMUONs.Include(p => p.SINHVIEN)
                                    .Include(p => p.CHITIETPHIEUMUONs.Select(ct => ct.THIETBI.DONGTHIETBI))
                                    .Include(p => p.CHITIETPHIEUMUONs.Select(ct => ct.THIETBI.PHONG))
                                    .FirstOrDefaultAsync(p => p.MAPM.Trim() == cleanId);

            if (phieu == null) phieu = await db.PHIEUMUONs.FindAsync(cleanId);
            if (phieu == null) return HttpNotFound();

            if (!string.IsNullOrEmpty(phieu.MANV))
                phieu.NHANVIEN = await db.NHANVIENs.FirstOrDefaultAsync(n => n.MANV.Trim() == phieu.MANV.Trim());

            return View(phieu);
        }

        protected override void Dispose(bool disposing) { if (disposing) db.Dispose(); base.Dispose(disposing); }
    }
}