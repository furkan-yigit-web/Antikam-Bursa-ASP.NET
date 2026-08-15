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
using System.Data.Entity.Validation;

namespace Antikam_Bursa.Controllers
{
    public class SaticiController : Controller
    {
        private antikam_bursa_vtEntities db = new antikam_bursa_vtEntities();

        // GET: Satici
        public async Task<ActionResult> satici_gor_adm(int? sayfa)
        {
            if (Session["Admin"] == null)
                return HttpNotFound();
            else
            {
                sayfa = sayfa ?? 1;
                var saticilar = await db.Satici.ToListAsync();
                IPagedList<Satici> saticiList = saticilar.ToPagedList((int)sayfa, 4);
                return View(saticiList);
            }
        }

        public async Task<ActionResult> Hesabim()
        {
            if (Session["Satici"] == null)
               return RedirectToAction("login", "Satici");
            else
            {
                var satici = await db.Satici.FindAsync((int)Session["Satici"]);
                if (satici == null)
                { return RedirectToAction("login", "Satici"); }
                ViewBag.Satici_K_Adi = satici.Satici_K_Adi;
                Session["SaticiAdi"] = satici.Satici_K_Adi;
                Session["SaticiEmail"] = satici.SaticiEmail;
                return View(satici);
            }               
        }


        public ActionResult login()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> login(string SaticiGiris, string SaticiSifre)
        {
            if (SaticiGiris=="" || SaticiSifre =="")
            {
                ViewBag.msj = "Lütfen kullanıcı adı/e-posta ve şifrenizi giriniz";
                return View();
            }
            var saticiGiris = await db.Satici.FirstOrDefaultAsync(x => (x.Satici_K_Adi == SaticiGiris || x.SaticiEmail == SaticiGiris)
            && x.SaticiSifre == SaticiSifre);
            if (saticiGiris == null)
                ViewBag.msj = "Kullanıcı adı/e-posta veya şifreniz yanlış.";
            else
            {
                Session["Satici"] = saticiGiris.SaticiId;
                Session["SaticiAdi"] = saticiGiris.Satici_K_Adi;
                Session["SaticiEmail"] = saticiGiris.SaticiEmail;

                Session["OnayBekleniyor"] = await db.Siparis.AnyAsync(x => x.SaticiId == saticiGiris.SaticiId
                && x.SipDurumu == "Onay Bekliyor"); //any true/false döndürür

                return RedirectToAction("Hesabim", "Satici");
            }
            return View();

        }

        // GET: Satici/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Satici/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Satici_K_Adi,SaticiTC,SaticiTel,SaticiEmail,SaticiAdres,SaticiSifre, SaticiSifreOnay")] Satici satici)
        {
            try
            {
                if (await db.Satici.AnyAsync(x => x.Satici_K_Adi == satici.Satici_K_Adi))
                    ModelState.AddModelError("Satici_K_Adi", "Bu kullanıcı adı kullanımda, başka bir kullanıcı adı deneyiniz.");
                if (await db.Satici.AnyAsync(x => x.SaticiEmail == satici.SaticiEmail))
                    ModelState.AddModelError("SaticiEmail", "Bu e-posta adresi sistemde kayıtlı, başka bir e-posta adresi giriniz.");
                if (await db.Satici.AnyAsync(x => x.SaticiTel == satici.SaticiTel))
                    ModelState.AddModelError("SaticiTel", "Bu telefon numarası sistemde kayıtlı, başka bir telefon numarası giriniz.");
                if (ModelState.IsValid)
                {
                    db.Satici.Add(satici);
                    await db.SaveChangesAsync();
                    TempData["toastMesaj"] = "Hesap başarıyla oluşturuldu."; //sayfa değişiyorsa TempData
                    TempData["toastTip"] = "basari";
                    Session["Satici"] = satici.SaticiId;
                    return RedirectToAction("Hesabim", "Satici");
                }
                else
                {
                    //ViewBag.msg = "Satıcı hesabı oluşturulamadı";
                    ViewBag.toastMesaj = "Hesap oluşturulamadı."; //aynı sayfada kalıyorsa viewbag
                    ViewBag.toastTip = "hata";
                    return View();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException.Message.Contains("SaticiEmail"))
                {
                    ViewBag.toastMesaj = "Bu E-posta sistemimizde kayıtlı, lütfen başka bir E-posta adresi deneyiniz.";
                    ViewBag.toastTip = "hata";
                }
                return View();
            }
        }

        // GET: Satici/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("login");
            }
            Satici satici = await db.Satici.FindAsync(id);
            ViewBag.Satici_K_Adi = satici.Satici_K_Adi;
            if (satici == null)
            {
                return RedirectToAction("login");
            }
            satici.SaticiSifreOnay = satici.SaticiSifre;
            ViewBag.Satici_K_Adi = satici.Satici_K_Adi;
            return View(satici);
        }

        // POST: Satici/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "SaticiId,Satici_K_Adi,SaticiTC,SaticiTel,SaticiEmail,SaticiAdres,SaticiSifre,SaticiSifreOnay")] Satici satici)
        {
            if (ModelState.IsValid)
            {
                db.Entry(satici).State = EntityState.Modified;
                await db.SaveChangesAsync();
                TempData["toastMesaj"] = "Hesap bilgileri güncellendi."; 
                TempData["toastTip"] = "basari";
                return RedirectToAction("Hesabim");
            }
            else
            {
                ViewBag.toastMesaj = "Hesap bilgileri güncellenemedi."; 
                ViewBag.toastTip = "hata";

            }
            ViewBag.Satici_K_Adi = satici.Satici_K_Adi;
            return View(satici);
        }

        public async Task<ActionResult> sifre_degistir()
        {
            if (Session["Satici"] == null)
                return RedirectToAction("login");
            else
            {
                var satici = await db.Satici.FindAsync(Session["Satici"]);
                ViewBag.Satici_K_Adi = satici.Satici_K_Adi;
                return View(satici);
            }
        }
        [HttpPost]
        public async Task<ActionResult> sifre_degistir(string eskiSifre, string SaticiSifre, string SaticiSifreOnay)
        {
            if (Session["Satici"] == null)
                return HttpNotFound(); 
            var satici = await db.Satici.FindAsync(Session["Satici"]);
            ViewBag.Satici_K_Adi = satici.Satici_K_Adi;
            if (ModelState.IsValid)
            {
                if (eskiSifre == satici.SaticiSifre)
                {
                    if (SaticiSifre == SaticiSifreOnay)
                    {
                        satici.SaticiSifre = SaticiSifre;
                        satici.SaticiSifreOnay = SaticiSifreOnay;
                        try { await db.SaveChangesAsync(); }
                        catch (DbEntityValidationException ex)
                        {
                            var hatalar = ex.EntityValidationErrors
                                .SelectMany(v => v.ValidationErrors)
                                .Select(e => e.PropertyName + ": " + e.ErrorMessage)
                                .ToList();
                            ViewBag.ex = "Hata: " + string.Join(" | ", hatalar);
                        }
                        ViewBag.toastMesaj = "Şifre güncellendi";
                        ViewBag.toastTip = "basari";
                    }
                    else
                        ViewBag.hataMsj = "Şifreler eşleşmiyor.";
                }
                else
                    ViewBag.hataMsj = "Şifreniz yanlış.";
            }
            return View(satici);
        }

        // GET: Satici/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Satici satici = await db.Satici.FindAsync(id);
            if (satici == null)
            {
                return HttpNotFound();
            }
            return View(satici);
        }

        // POST: Satici/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            if (Session["Admin"]==null && Session["Satici"]==null)
            {
                return new HttpStatusCodeResult(403); //forbidden
            }

            if (Session["Satici"]!=null && (int)Session["Satici"]!=id)
            {
                return new HttpStatusCodeResult(403);
            }

            Satici satici = await db.Satici.FindAsync(id);
            if (satici==null)
            {
                return HttpNotFound();
            }

          //  ViewBag.Satici_K_Adi = satici.Satici_K_Adi;

            bool sipKontrol = await db.Siparis.AnyAsync(x => x.SaticiId==id);
            bool favKontrol = await db.Favori.AnyAsync(x => x.Urun.SaticiId == id);
            bool urunKontrol = await db.Urun.AnyAsync(x => x.SaticiId == id);
            bool silmeEngeli = sipKontrol || favKontrol || urunKontrol;

            if (silmeEngeli)
            {
                return Json(new { basarili = false, mesaj = "Bu satıcıya ait ürün, sipariş veya favori kayıtları olduğu için hesap silinemiyor." });
            }
            bool kendiHesabiniSildi = Session["Satici"] != null && (int)Session["Satici"] == id;

            db.Satici.Remove(satici);
            await db.SaveChangesAsync();

            if (kendiHesabiniSildi)
            {
                Session.Clear();
                Session.Abandon();
            }

            return Json(new { basarili = true, mesaj = "Satıcı hesabı silindi.", yonlendir = kendiHesabiniSildi });
        }

    }
}
