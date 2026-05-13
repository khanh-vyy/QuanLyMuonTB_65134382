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
    public class Account_65134382Controller : Controller
    {
        private readonly ToolDbContext db = new ToolDbContext();

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = db.TAIKHOANs
                             .AsNoTracking()
                             .FirstOrDefault(u => u.TENDANGNHAP == model.TenDangNhap && u.MATKHAU == model.MatKhau);

                if (user != null)
                {
                    Session["UserAccount"] = user.TENDANGNHAP;
                    Session["UserRole"] = user.LOAITK.ToString(); 
                    string hoTen = "Người dùng";
                    if (user.LOAITK == 1 || user.LOAITK == 2)
                    {
                        var nv = db.NHANVIENs.AsNoTracking().FirstOrDefault(n => n.MANV == user.TENDANGNHAP);
                        if (nv != null)
                        {
                            hoTen = nv.TENNV;
                            Session["MaNV"] = nv.MANV; 
                        }
                    }
                    else if (user.LOAITK == 3)
                    {
                        var sv = db.SINHVIENs.AsNoTracking().FirstOrDefault(s => s.MASV == user.TENDANGNHAP);
                        if (sv != null)
                        {
                            hoTen = sv.TENSV;
                            Session["MaSV"] = sv.MASV;
                        }
                    }
                    Session["UserFullName"] = hoTen;
                    return RedirectToAction("Index", "Home");
                }
                ViewBag.Error = "Tài khoản hoặc mật khẩu không chính xác.";
            }
            return View(model);
        }

        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var account = db.TAIKHOANs.FirstOrDefault(t => t.TENDANGNHAP == model.TenDangNhap);

                if (account != null)
                {
                    bool isValidUser = false;

                    if (account.LOAITK == 1 || account.LOAITK == 2)
                    {
                        isValidUser = db.NHANVIENs.Any(n => n.MANV == model.TenDangNhap && n.SDT == model.SoDienThoai);
                    }
                    else if (account.LOAITK == 3)
                    {
                        isValidUser = db.SINHVIENs.Any(s => s.MASV == model.TenDangNhap && s.SDT == model.SoDienThoai);
                    }

                    if (isValidUser)
                    {
                        account.MATKHAU = model.MatKhauMoi;
                        db.Entry(account).State = EntityState.Modified;
                        db.SaveChanges();

                        TempData["Success"] = "Cập nhật mật khẩu thành công!";
                        return RedirectToAction("Login");
                    }
                }
                ViewBag.Error = "Thông tin tài khoản hoặc số điện thoại không chính xác.";
            }
            return View(model);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon(); 
            return RedirectToAction("Login");
        }
    }
}