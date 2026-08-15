using Antikam_Bursa.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Antikam_Bursa.Controllers
{
    public class AdminController : Controller
    {
        private antikam_bursa_vtEntities db = new antikam_bursa_vtEntities();

        public ActionResult AdminLogin()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> AdminLogin(string AdminGiris, string AdminSifre)
        {
            if (string.IsNullOrEmpty(AdminGiris) || string.IsNullOrWhiteSpace(AdminSifre))
            {
                ViewBag.msj = "Lütfen kullanıcı adı ve şifre giriniz.";
                return View();
            }

            var admin = await db.Admin.FirstOrDefaultAsync(x => x.Admin_K_Adi == AdminGiris && x.AdminSifre == AdminSifre);

            if (admin==null)
                ViewBag.msj = "Kullanıcı adı veya şifre yanlış.";
            else
            {
                Session["Admin"] = admin;
                return RedirectToAction("GenelBakis", "Admin");
            }

            return View();
        }

        // GET: Admin
        public async Task<ActionResult> GenelBakis()
        {
            if (Session["Admin"] == null)
                return HttpNotFound();
            else
            {
                ViewBag.KullaniciSayisi = await db.Kullanici.CountAsync();
                ViewBag.SaticiSayisi = await db.Satici.CountAsync();
                ViewBag.UrunSayisi = await db.Urun.CountAsync();
                var otuzGunOncesi = DateTime.Now.AddDays(-30);
                ViewBag.SipSayisi = await db.Siparis.Where(x => x.SipTarih >= otuzGunOncesi)
                    .CountAsync();
                return View();
            }
        }
        
    }
}