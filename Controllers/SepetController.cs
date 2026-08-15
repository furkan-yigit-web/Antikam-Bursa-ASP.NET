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
    public class SepetController : Controller
    {
        antikam_bursa_vtEntities db = new antikam_bursa_vtEntities();
        // GET: Sepet
        public ActionResult Sepetim()
        {
            if (Session["Kullanici"]==null)
            {
                TempData["toastMesaj"] = "Sepete ürün eklemek için giriş yapmalısınız."; 
                TempData["toastTip"] = "hata";
                TempData["HataMsj"] = "Sepete ürün eklemek için giriş yapmalısınız.";
                return RedirectToAction("login", "Kullanici");
            }
            else
            {
                var sepet = Session["Sepet"] as List<SepetItem> ?? new List<SepetItem>();
                return View(sepet);
            }
        }

        public async Task<ActionResult> SepeteEkle(int id)
        {
            if (Session["Kullanici"] == null)
            {
                TempData["toastMesaj"] = "Sepete ürün eklemek için giriş yapmalısınız.";
                TempData["toastTip"] = "hata";
                TempData["HataMsj"] = "Sepete ürün eklemek için giriş yapmalısınız.";
                return RedirectToAction("login", "Kullanici");
            }
            else
            {
                int kullaniciId = (int)Session["Kullanici"];
                var urun = await db.Urun.FindAsync(id);
                var sepet = Session["Sepet"] as List<SepetItem> ?? new List<SepetItem>();
                var mevcutUrun = sepet.FirstOrDefault(x => x.UrunId == id);
                if (mevcutUrun == null)
                {
                    sepet.Add(new SepetItem
                    {
                        UrunId = urun.UrunId,
                        UrunAdi = urun.UrunAdi,
                        SaticiAdi = urun.Satici.Satici_K_Adi,
                        BirimFiyat = urun.U_Fiyat,
                        Adet = 1,
                        ResimYolu = urun.Resimler.FirstOrDefault(x => x.Kapakmi == true)?.ResimAdi ?? "~/Content/images/urun_resimleri/no_image.jpg"
                    });
                    TempData["toastMesaj"] = "Ürün sepete eklendi.";
                    TempData["toastTip"] = "basari";
                }
                else
                {
                    if (mevcutUrun.Adet>=urun.U_Stok)
                    {
                        TempData["toastMesaj"] = "Stok adedi üzerinde ürün sepete eklenemez.";
                        TempData["toastTip"] = "hata";
                    }    
                    else
                    {
                        mevcutUrun.Adet += 1;
                        TempData["toastMesaj"] = "Ürün sepete eklendi.";
                        TempData["toastTip"] = "basari";
                    }
                }
                Session["Sepet"] = sepet;
                return Redirect(Request.UrlReferrer?.ToString() ?? Url.Action("alisveris", "Urun"));
            }
        }

        [HttpPost]
        public async Task<ActionResult> AdetGuncelle(int urunId, int yon) // yon: 1 = artır, -1 = azalt
        {
            var sepet = Session["Sepet"] as List<SepetItem> ?? new List<SepetItem>();
            var urun = sepet.FirstOrDefault(x => x.UrunId == urunId);

            if (urun == null)
                return Json(new { basarili = false });

            var dbUrun = await db.Urun.FirstOrDefaultAsync(x => x.UrunId == urunId);
            if (dbUrun == null)
                return Json(new { basarili = false, mesaj = "Ürün artık mevcut değil." });
            int stok = dbUrun.U_Stok;

            string uyari = null;

            urun.Adet += yon;

            if (urun.Adet < 1)
                urun.Adet = 1; // 0'a inemeyecek
            else if (urun.Adet > stok)
            {
                urun.Adet = stok;
                uyari = "Stok adedi üzerinde ürün sepete eklenemez.";
            }

            Session["Sepet"] = sepet;

            var toplam = sepet.Sum(x => x.BirimFiyat * x.Adet);
            var satirToplam = urun.BirimFiyat * urun.Adet;

            return Json(new
            {
                basarili = true,
                yeniAdet = urun.Adet,
                satirToplam = satirToplam.ToString("N0") + " ₺",
                genelToplam = toplam.ToString("N0") + " ₺",
                uyari = uyari
            });
        }

        public ActionResult SepettenSil(int id)
        {
            var sepet = Session["Sepet"] as List<SepetItem> ?? new List<SepetItem>();
            var urun = sepet.FirstOrDefault(x => x.UrunId == id);

            if (urun != null)
            {
                sepet.Remove(urun);
                return Json(new
                {
                    basarili = true,
                    mesaj = "Ürün sepetten kaldırıldı.",
                    tip = "basari"
                }, JsonRequestBehavior.AllowGet);
            }

            Session["Sepet"] = sepet;

            return new HttpStatusCodeResult(200);
        }
    }
}