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
    public class HomeController : Controller
    {
        public async Task<ActionResult> Index()
        {
            antikam_bursa_vtEntities db = new antikam_bursa_vtEntities();
            //en çok favorilenen ilk 3 ürünü bulmak için
            var favoriler = await db.Favori.GroupBy(x => x.UrunId).OrderByDescending(x => x.Count()).Take(3).Select(x=>x.Key)
                .ToListAsync();
            var favoriUrunler = await db.Urun.Where(x => favoriler.Contains(x.UrunId)).ToListAsync();
            return View(favoriUrunler);
        }

        public ActionResult Donemler()
        {
            return View();
        }
        public ActionResult Bursa()
        {
            return View();
        }
        public ActionResult Hakkimizda()
        {
            return View();
        }

        public ActionResult logout()
        {
            Session.Clear();
            Session.Abandon();
            TempData["toastMesaj"] = "Çıkış yapıldı."; 
            TempData["toastTip"] = "basari";
            return RedirectToAction("Index", "Home");
        }
    }
}