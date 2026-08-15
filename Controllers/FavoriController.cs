using Antikam_Bursa.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using PagedList;
using System.Data.Entity;

namespace Antikam_Bursa.Controllers
{
    public class FavoriController : Controller
    {
        antikam_bursa_vtEntities db = new antikam_bursa_vtEntities();

        // GET: Favori
        public async Task<ActionResult> Favorilerim(int? sayfa)
        {
            int sayfaNo = sayfa ?? 1;
            if (Session["Kullanici"] == null)
                return RedirectToAction("login", "Kullanici");

            int kullaniciId = (int)Session["Kullanici"];
            var favoriItemler = await db.Favori.Where(x => x.K_Id == kullaniciId)
                .Include(x=>x.Urun.Resimler).ToListAsync();
            var favoriList = favoriItemler.ToPagedList(sayfaNo, 10);
            return View(favoriList);
        }

        public async Task<ActionResult> FavoriEkle(int? id)
        {
            if (id == null)
                return HttpNotFound();

            if (Session["Kullanici"] == null)
            {
                TempData["toastMesaj"] = "Favorilere eklemek için giriş yapmalısınız.";
                TempData["toastTip"] = "hata";
                TempData["HataMsj"] = "Favorilere eklemek için giriş yapmalısınız.";
                return RedirectToAction("login", "Kullanici");
            }

            int kullaniciId = (int)Session["Kullanici"];

            var urun = await db.Urun.FindAsync(id);
            if (urun == null)
                return HttpNotFound();

            var yeniFavori = new Favori
            {
                K_Id = kullaniciId,
                UrunId = (int)id
            };
            try 
            {
                db.Favori.Add(yeniFavori);
                await db.SaveChangesAsync(); 
            }
            catch
            {
                TempData["toastMesaj"] = "Ürün favorilere eklenemedi.";
                TempData["toastTip"] = "hata";
                return new HttpStatusCodeResult(500);
            }
            TempData["toastMesaj"] = "Ürün favorilere eklendi.";
            TempData["toastTip"] = "basari";
            return Redirect(Request.UrlReferrer?.ToString() ?? Url.Action("Details", "Urun", new { id = id }));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> FavoridenCikar(int id)
        {

            int kullaniciId = (int)Session["Kullanici"];

            var favori = await db.Favori.FirstOrDefaultAsync(x => x.K_Id == kullaniciId && x.UrunId == id);
            if (favori == null)
            {
                return HttpNotFound();            
            }

            db.Favori.Remove(favori);
            await db.SaveChangesAsync();

            return Json(new{basarili = true,mesaj = "Ürün favorilerden çıkarıldı."});
        }

        /*public async Task<ActionResult> FavoridenCikar(int? id)   //sonradan json return etmeye karar verdim,                                         
        {                                                           // hangi sayfadan çağrılırsa çağrılsın sayfayı yenileyecek
            if (id == null)
                return HttpNotFound();

            if (Session["Kullanici"] == null)
            {
                return RedirectToAction("login", "Kullanici");
            }
            int kullaniciId = (int)Session["Kullanici"];

            var favori = await db.Favori.FirstOrDefaultAsync(x => x.K_Id == kullaniciId && x.UrunId == id);
            if (favori!=null)
            { 
            db.Favori.Remove(favori);
            await db.SaveChangesAsync();
                TempData["toastMesaj"] = "Ürün favorilerden çıkarıldı.";
                TempData["toastTip"] = "basari";
            }
            return Redirect(Request.UrlReferrer?.ToString() ?? Url.Action("Details", "Urun", new { id = id }));
        }

        public async Task<ActionResult> FavoridenCikarOnay(int? id) //favorilerim sayfasında çıkarırsa
        {                                                          //bu js/modal pencere kullandığı için json döndürüyor
            if (id == null)
                return Json(new { basarili = false });

            if (Session["Kullanici"] == null)
            {
                return Json(new { basarili = false, girisGerekli = true });
            }
            int kullaniciId = (int)Session["Kullanici"];

            var favori = await db.Favori.FirstOrDefaultAsync(x => x.K_Id == kullaniciId && x.UrunId == id);
            if (favori != null)
            {
                db.Favori.Remove(favori);
                await db.SaveChangesAsync();
            }
            return Json(new { basarili = true });
        }
        */
    }
}