using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Antikam_Bursa.Models;
using PagedList;

namespace Antikam_Bursa.Controllers
{
    public class KullaniciController : Controller
    {
        private antikam_bursa_vtEntities db = new antikam_bursa_vtEntities();

        // GET: Kullanici
        public async Task<ActionResult> kul_gor_adm(int? sayfa, string arama)
        {
            if (Session["Admin"] == null)
                return HttpNotFound();

            sayfa = sayfa ?? 1;
            var kullanici = db.Kullanici.Include(k => k.Sehir).AsQueryable();

            if (!string.IsNullOrEmpty(arama))
            {
                kullanici = kullanici.Where(x => x.K_Adi.Contains(arama));
            }
            var kullaniciListesi = await kullanici.ToListAsync();
            IPagedList<Kullanici> kullaniciList = kullaniciListesi.ToPagedList((int)sayfa, 5);
            return View(kullaniciList);
        }

        public ActionResult login()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> login(string giris, string sifre)
        {
            if (giris == "" || sifre == "")
            {
                ViewBag.msj = "Lütfen kullanıcı adı/e-posta ve şifrenizi giriniz";
                return View();
            }
            var kullanici = await db.Kullanici.FirstOrDefaultAsync(x => (x.K_Adi==giris || x.K_Email==giris) && x.K_Sifre==sifre);
            if (kullanici == null)
                ViewBag.msj = "Kullanıcı adı/e-posta veya şifreniz yanlış.";
            else
            {
                Session["Kullanici"] = kullanici.K_Id;
                Session["KullaniciKadi"] = kullanici.K_Adi;
                Session["KullaniciAdSoyad"] = kullanici.K_AdSoyad;
                return RedirectToAction("Index", "Home");
            }
            return View();

        }

        // GET: Kullanici/Details/5
        public async Task<ActionResult> Hesabim()
        {
            if (Session["Kullanici"]!=null)
            {
                int id = (int)Session["Kullanici"];
                Kullanici kullanici = await db.Kullanici.FindAsync(id);
                return View(kullanici);
            }
            else
                return RedirectToAction("login", "Kullanici");
        }

        // GET: Kullanici/Create
        public ActionResult kaydol()
        {
            ViewBag.K_SehirId = new SelectList(db.Sehir, "SehirId", "SehirAdi");
            return View();
        }

        // POST: Kullanici/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> kaydol([Bind(Include = "K_Id,K_Adi,K_Sifre,K_SifreOnay,K_AdSoyad,K_Dogtar,K_SehirId,K_Adres,K_Tel,K_Email,K_Cinsiyet")] Kullanici kullanici)
        {
            if (await db.Kullanici.AnyAsync(x => x.K_Adi == kullanici.K_Adi))
                ModelState.AddModelError("K_Adi","Bu kullanıcı adı kullanımda, başka bir kullanıcı adı deneyiniz.");
            if (await db.Kullanici.AnyAsync(x=>x.K_Email==kullanici.K_Email))
                    ModelState.AddModelError("K_Email", "Bu e-posta adresi sistemde kayıtlı, başka bir e-posta adresi giriniz.");
            if (await db.Kullanici.AnyAsync(x=>x.K_Tel==kullanici.K_Tel))
                    ModelState.AddModelError("K_Tel","Bu telefon numarası sistemde kayıtlı, başka bir telefon numarası giriniz.");
            if (ModelState.IsValid)
            {
                    db.Kullanici.Add(kullanici);
                    await db.SaveChangesAsync();
                    TempData["toastMesaj"] = "Hesap başarıyla oluşturuldu."; //sayfa değişiyorsa TempData
                    TempData["toastTip"] = "basari";
                Session["Kullanici"] = kullanici.K_Id;
                Session["KullaniciKadi"] = kullanici.K_Adi;
                Session["KullaniciAdSoyad"] = kullanici.K_AdSoyad;
                return RedirectToAction("Index", "Home");
                
            }
            else
            {
                ViewBag.toastMesaj = "Hesap oluşturulamadı."; //aynı sayfada kalıyorsa viewbag
                ViewBag.toastTip = "hata";
            }

            ViewBag.K_SehirId = new SelectList(db.Sehir, "SehirId", "SehirAdi", kullanici.K_SehirId);
            return View(kullanici);
        }

        public List<SelectListItem> cinsiyetListele(int? seciliDeger = null)
        {
            List<SelectListItem> CinsiyetList = new List<SelectListItem>();
            CinsiyetList.Add(new SelectListItem
            {
                Text = "Unisex/Belirtilmiyor",
                Value = 0.ToString(),
                Selected = (seciliDeger == 0)
            });
            CinsiyetList.Add(new SelectListItem
            {
                Text = "Kadın",
                Value = 1.ToString(),
                Selected = (seciliDeger == 1)
            });
            CinsiyetList.Add(new SelectListItem
            {
                Text = "Erkek",
                Value = 2.ToString(),
                Selected = (seciliDeger == 2)
            });
            return CinsiyetList;
        }

        // GET: Kullanici/Edit/5
        public async Task<ActionResult> Duzenle(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            if (id!=(int)Session["Kullanici"])
            {
                return HttpNotFound();
            }
            Kullanici kullanici = await db.Kullanici.FindAsync(id);
            if (kullanici == null)
            {
                return HttpNotFound();
            }
            ViewBag.K_SehirId = new SelectList(db.Sehir, "SehirId", "SehirAdi", kullanici.K_SehirId);
            ViewBag.K_Cinsiyet = cinsiyetListele(kullanici.K_Cinsiyet);
            kullanici.K_SifreOnay = kullanici.K_Sifre;
            return View(kullanici);
        }

        // POST: Kullanici/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Duzenle([Bind(Include = "K_Id,K_Adi,K_Sifre,K_SifreOnay,K_AdSoyad,K_Dogtar,K_SehirId,K_Adres,K_Tel,K_Email,K_Cinsiyet")] Kullanici kullanici)
        {
            if (ModelState.IsValid)
            {
                db.Entry(kullanici).State = EntityState.Modified;
                await db.SaveChangesAsync();
                ViewBag.ToastMesaj = "Bilgileriniz başarıyla güncellendi.";
                ViewBag.ToastTip = "basari";
            }
            else
            {
                ViewBag.ToastMesaj = "Bilgileriniz güncellenemedi.";
                ViewBag.ToastTip = "hata";
            }
            ViewBag.K_SehirId = new SelectList(db.Sehir, "SehirId", "SehirAdi", kullanici.K_SehirId);
            ViewBag.K_Cinsiyet = cinsiyetListele(kullanici.K_Cinsiyet);
            return View(kullanici);
        }

        public async Task<ActionResult> sifremi_degistir()
        {
            if (Session["Kullanici"] == null)
                return RedirectToAction("login");
            else
            {
                var kullanici = await db.Kullanici.FindAsync(Session["Kullanici"]);
                ViewBag.K_Adi = kullanici.K_Adi;
                return View(kullanici);
            }
        }
        [HttpPost]
        public async Task<ActionResult> sifremi_degistir(string eskiSifre, string yeniSifre, string yeniSifreOnay)
        {
            var kullanici = await db.Kullanici.FindAsync(Session["Kullanici"]);
            ViewBag.K_Adi = kullanici.K_Adi;
            if (eskiSifre == kullanici.K_Sifre)
            {
                if ((yeniSifre!=null && yeniSifreOnay!=null) && yeniSifre == yeniSifreOnay)
                {
                    kullanici.K_Sifre = yeniSifre;
                    kullanici.K_SifreOnay = yeniSifreOnay;
                    await db.SaveChangesAsync();
                    ViewBag.toastMesaj = "Şifre güncellendi";
                    ViewBag.toastTip = "basari";
                }
                else
                    ViewBag.hataMsj = "Şifreler eşleşmiyor.";
            }
            else
                ViewBag.hataMsj = "Şifreniz yanlış.";
            return View(kullanici);
        }

        // GET: Kullanici/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Kullanici kullanici = await db.Kullanici.FindAsync(id);
            if (kullanici == null)
            {
                return HttpNotFound();
            }
            return View(kullanici);
        }

        // POST: Kullanici/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            if (Session["Admin"] == null && Session["Kullanici"] == null)
            {
                return new HttpStatusCodeResult(403); //forbidden
            }

            if (Session["Kullanici"] !=null && (int)Session["Kullanici"] !=id)
            {
                return new HttpStatusCodeResult(403);
            }

            Kullanici kullanici = await db.Kullanici.FindAsync(id);
            if (kullanici==null)
            {
                return HttpNotFound();
            }

            bool sipKontrol = await db.Siparis.AnyAsync(x => x.K_Id == id);
            bool favKontrol = await db.Favori.AnyAsync(x => x.K_Id == id);

            if (sipKontrol)
            {
                return Json(new { basarili = false, mesaj = "Sipariş kaydı olan kullanıcı silinemez." });
            }
            else
            {
                if (favKontrol)
                {
                    var silinecekFavoriler = await db.Favori.Where(x => x.K_Id == id).ToListAsync();
                    db.Favori.RemoveRange(silinecekFavoriler);
                }
                db.Kullanici.Remove(kullanici);
                await db.SaveChangesAsync();

                bool kendiHesabiniSildi = Session["Kullanici"] != null && (int)Session["Kullanici"] == id;

                if (kendiHesabiniSildi)
                {
                    Session.Abandon();
                    Session.Clear();
                }
                return Json(new { basarili = true, mesaj = "Kullanıcı silindi.", yonlendir = kendiHesabiniSildi });
            }
        }

    }
}
