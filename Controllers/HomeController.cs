using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QuanLyMuonTB_65134382.Models;
using QuanLyMuonTB_65134382.Data;
using System.Data.Entity;

namespace QuanLyMuonTB_65134382.Controllers
{
    public class HomeController : Controller
    {
        private readonly ToolDbContext _context = new ToolDbContext();

        public ActionResult Index()
        {
            if (Session["UserRole"] == null)
            {
                return RedirectToAction("Login", "Account_65134382");
            }

            string role = Session["UserRole"].ToString();
            DateTime today = DateTime.Today;
            ViewBag.Today = today.ToString("dd/MM/yyyy");

            if (role == "1" || role == "2") 
            {
                ViewBag.ThietBiCount = _context.THIETBIs.Count();
                ViewBag.SvCount = _context.SINHVIENs.Count();
                ViewBag.PhieutodayCount = _context.PHIEUMUONs.Count(p => DbFunctions.TruncateTime(p.NGAYMUON) == today);
                ViewBag.PendingCount = _context.PHIEUMUONs.Count(p => p.TRANGTHAI == "Chờ duyệt");

                ViewBag.DangSuaCount = _context.PHIEUSUAs.Count(p => p.TRANGTHAI == "Đang sửa");
                ViewBag.DaXongCount = _context.PHIEUSUAs.Count(p => p.TRANGTHAI == "Đã xong");
                ViewBag.ChoSuaCount = _context.PHIEUSUAs.Count(p => p.TRANGTHAI == "Chờ sửa");
                ViewBag.DaHuyCount = _context.PHIEUSUAs.Count(p => p.TRANGTHAI == "Đã hủy");

                if (role == "1")
                {

                    ViewBag.TotalRepairCost = _context.PHIEUSUAs
                        .Where(p => p.TRANGTHAI == "Đã xong")
                        .AsEnumerable()
                        .Sum(p => p.TONGCHIPHI ?? 0);
                }
                else
                {
                    ViewBag.TotalRepairCost = null; 
                }
            }
            else if (role == "3") 
            {
                string maSV = Session["MaSV"]?.ToString();
                ViewBag.MyDeviceCount = _context.CHITIETPHIEUMUONs
                    .Count(c => c.PHIEUMUON.MASV == maSV && c.NGAYTRA == null);
                ViewBag.MyPendingCount = _context.PHIEUMUONs
                    .Count(p => p.MASV == maSV && p.TRANGTHAI == "Chờ duyệt");
            }

            return View();
        }

        [HttpGet]
        public JsonResult GetChartData()
        {
            var data = _context.PHIEUSUAs
                .GroupBy(p => p.TRANGTHAI)
                .Select(g => new {
                    Status = g.Key ?? "Chưa xác định",
                    Count = g.Count()
                })
                .ToList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _context.Dispose();
            base.Dispose(disposing);
        }
    }
}