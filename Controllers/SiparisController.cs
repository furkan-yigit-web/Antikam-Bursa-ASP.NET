using Antikam_Bursa.Helpers;
using Antikam_Bursa.Models;
using CrystalDecisions.CrystalReports.Engine;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Antikam_Bursa.Controllers
{
    public class SiparisController : Controller
    {
        private antikam_bursa_vtEntities db = new antikam_bursa_vtEntities();

        // GET: Siparis
        public async Task<ActionResult> siparis_gor_adm(int? sayfa, string sipDurum, byte? zamanFiltre, int? saticiId) //admin (tüm siparişler)
        {
            if (Session["Admin"] == null)
                return HttpNotFound();

            var guncelleme = new vtMetodlar();      //siparişler her görüntülendiğinde bu metod çağrılacak, durumları güncellenecek
            await guncelleme.SiparisDurumGuncelle();

            int sayfaNo = sayfa ?? 1;

            var siparisler = db.Siparis.AsQueryable();

            if (!String.IsNullOrEmpty(sipDurum))
            {
                siparisler = siparisler.Where(x => x.SipDurumu == sipDurum); 
            }
            if (saticiId.HasValue)
            {
                siparisler = siparisler.Where(x => x.SaticiId == saticiId);
            }
            DateTime? zamanAraligi = null;
            switch (zamanFiltre)
            {
                case 1:
                    zamanAraligi = DateTime.Now.AddDays(-30);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
                case 2:
                    zamanAraligi = DateTime.Now.AddMonths(-3);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
                case 3:
                    zamanAraligi = DateTime.Now.AddYears(-1);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
            }

            var sipListe = await siparisler.ToListAsync();
            var siparisList = sipListe.OrderByDescending(x => x.SipTarih).ToPagedList(sayfaNo, 10);
            ViewBag.SeciliDurum = sipDurum;
            List<Satici> satici_list = await db.Satici.ToListAsync();
            ViewBag.SaticiListesi = satici_list;
            ViewBag.SaticiId = new SelectList(satici_list, "SaticiId", "Satici_K_Adi", saticiId);
            ViewBag.SeciliSaticiId = saticiId;
            ViewBag.SeciliZamanFiltre = zamanFiltre;
            return View(siparisList);

            //EK FİLTRELEMELER EKLEMEYİ UNUTMA
        }

        public async Task<ActionResult> Admin_sipgecmis_rapor(int id, string sipDurum, byte? zamanFiltre, int? sayfa) //kullanici siparisleri
        {
            if (Session["Admin"] == null)
                return new HttpStatusCodeResult(400);

            var siparisler = db.Siparis.Where(x=>x.K_Id==id);
            DateTime? zamanAraligi = null;
            switch (zamanFiltre)
            {
                case 1:
                    zamanAraligi = DateTime.Now.AddDays(-30);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
                case 2:
                    zamanAraligi = DateTime.Now.AddMonths(-3);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
                case 3:
                    zamanAraligi = DateTime.Now.AddYears(-1);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
            }
            var siparisListesi = await siparisler.OrderByDescending(x => x.SipTarih)
                .Include(x => x.Kullanici).Include(x => x.Urun).Include(x => x.Satici).ToListAsync();
            var raporListesi = siparisListesi.Select(x => new SiparisRaporModel
            {
                SipId = x.SipId,
                Satici_K_Adi = x.Satici.Satici_K_Adi,
                K_Adi = x.Kullanici.K_Adi,
                UrunAdi = x.Urun.UrunAdi,
                Adet = x.Adet,
                U_Fiyat = x.Urun.U_Fiyat,
                SipDurumu = x.SipDurumu,
                SipTarih = x.SipTarih
            }).ToList();

            if (!raporListesi.Any())
            {
                TempData["toastMesaj"] = "Veri içermeyen raporlar oluşturulamaz.";
                TempData["toastTip"] = "hata";
                return RedirectToAction("siparis_gor_adm", "Siparis");
            }
            ReportDocument rapor = new ReportDocument();
            rapor.Load(Server.MapPath("~/Reports/admin_siparis_rapor.rpt"));
            rapor.SetDataSource(raporListesi);
            Response.Buffer = false;
            Response.ClearContent();

            Stream stream = rapor.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
            stream.Seek(0, SeekOrigin.Begin);
            return File(stream, "application/pdf", "yonetim_siparis_raporu.pdf");
        }


            public async Task<ActionResult> Admin_sip_rapor(int? id, string sipDurum, byte? zamanFiltre, int? sayfa) //satici
        {
            if (Session["Admin"] == null)
                return new HttpStatusCodeResult(400);

            var siparisler = db.Siparis.AsQueryable();

            if (id.HasValue)
            {
                siparisler = siparisler.Where(x => x.SaticiId == id);
            }
            DateTime? zamanAraligi = null;
            switch (zamanFiltre)
            {
                case 1:
                    zamanAraligi = DateTime.Now.AddDays(-30);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
                case 2:
                    zamanAraligi = DateTime.Now.AddMonths(-3);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
                case 3:
                    zamanAraligi = DateTime.Now.AddYears(-1);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
            }
            if (!String.IsNullOrEmpty(sipDurum))
            {
                siparisler = siparisler.Where(x => x.SipDurumu == sipDurum);
            }
            var siparisListesi = await siparisler.OrderByDescending(x => x.SipTarih)
                .Include(x => x.Kullanici).Include(x => x.Urun).Include(x => x.Satici).ToListAsync();
            var raporListesi = siparisListesi.Select(x => new SiparisRaporModel
            {
                SipId = x.SipId,
                Satici_K_Adi = x.Satici.Satici_K_Adi,
                K_Adi = x.Kullanici.K_Adi,
                UrunAdi = x.Urun.UrunAdi,
                Adet = x.Adet,
                U_Fiyat = x.Urun.U_Fiyat,
                SipDurumu = x.SipDurumu,
                SipTarih = x.SipTarih
            }).ToList();

            if (!raporListesi.Any())
            {
                TempData["toastMesaj"] = "Veri içermeyen raporlar oluşturulamaz.";
                TempData["toastTip"] = "hata";
                return RedirectToAction("siparis_gor_adm", "Siparis");
            }
            ReportDocument rapor = new ReportDocument();
            rapor.Load(Server.MapPath("~/Reports/admin_siparis_rapor.rpt"));
            rapor.SetDataSource(raporListesi);
            Response.Buffer = false;
            Response.ClearContent();

            Stream stream = rapor.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
            stream.Seek(0, SeekOrigin.Begin);
            return File(stream, "application/pdf", "yonetim_siparis_raporu.pdf");
        }
        public async Task<ActionResult> Admin_aylik_sip_grafik(int? id)
        {
            if (Session["Admin"] == null)
                return new HttpStatusCodeResult(400);

            var siparisler = db.Siparis.AsQueryable();

            if (id.HasValue)
            {
                siparisler = siparisler.Where(x => x.SaticiId == id && x.SipDurumu!="İptal Edildi");
            }
            
            var siparisListesi = await siparisler.OrderByDescending(x => x.SipTarih)
                .Include(x => x.Urun).Include(x => x.Satici).ToListAsync();
            var raporListesi = siparisListesi
            .GroupBy(x => new
            {
                x.SaticiId,
                x.SipTarih.Year,
                x.SipTarih.Month
            })
        .OrderBy(x => x.Key.Year)
        .ThenBy(x => x.Key.Month)
        .Select(x => new SiparisGrafikModel
        {
            Satici_K_Adi = x.First().Satici.Satici_K_Adi,
            Donem = $"{x.Key.Month}/{x.Key.Year}",
            SiparisSayisi = x.Count(),
            Adet = x.Sum(y => y.Adet),
            ToplamTutar = x.Sum(y => y.Adet * y.Urun.U_Fiyat)
        })
        .ToList();
            if (raporListesi.Count() == 0)
            {
                TempData["toastMesaj"] = "Veri içermeyen raporlar oluşturulamaz.";
                TempData["toastTip"] = "hata";
                return RedirectToAction("siparis_gor_adm", "Siparis");
            }
            ReportDocument rapor = new ReportDocument();
            rapor.Load(Server.MapPath("~/Reports/satici_aylik_grafik.rpt"));
            rapor.SetDataSource(raporListesi);
            Response.Buffer = false;
            Response.ClearContent();

            Stream stream = rapor.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
            stream.Seek(0, SeekOrigin.Begin);
            return File(stream, "application/pdf", "yonetim_siparis_grafik.pdf");
        }


        [HttpPost]
        public async Task<ActionResult> SiparisIptal(int siparisId) //admin
        {
            if (Session["Admin"] == null)
                return RedirectToAction("login", "Admin");

            var siparis = await db.Siparis.FindAsync(siparisId);

            if (siparis != null && siparis.SipDurumu != "Teslim Edildi" && siparis.SipDurumu != "İptal Edildi")
            {
                siparis.SipDurumu = "İptal Edildi";
                var urun = await db.Urun.FindAsync(siparis.UrunId);
                urun.U_Stok += siparis.Adet;
                await db.SaveChangesAsync();
                return Json(new { basarili = true, mesaj = "Sipariş iptal edildi." });
            }
            else
            {
                return Json(new { basarili = false, mesaj = "Bu sipariş iptal edilemez." });
            }
        }

        public async Task<ActionResult> sip_gecmis_gor(int id, byte? zamanFiltre, int? sayfa) //admin (kullanıcı siparişleri)
        {
            if (Session["Admin"]==null)
            {
                return HttpNotFound();
            }
            int sayfaNo = sayfa ?? 1;
            var siparisler = db.Siparis.Where(x => x.K_Id == id);
            DateTime? zamanAraligi = null;
            switch (zamanFiltre)
            {
                case 1: zamanAraligi = DateTime.Now.AddDays(-30);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
                case 2: zamanAraligi = DateTime.Now.AddMonths(-3);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
                case 3: zamanAraligi = DateTime.Now.AddYears(-1);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
            }
            var sipListe = await siparisler.OrderByDescending(x=>x.SipTarih).ToListAsync();
            var siparisList = sipListe.ToPagedList(sayfaNo, 10);

            var kullanici = await db.Kullanici.FindAsync(id);
            ViewBag.KulAd = kullanici.K_Adi;
            ViewBag.KulAdSoyad = kullanici.K_AdSoyad;
            ViewBag.KullaniciId = id;        
            ViewBag.SeciliZamanFiltre = zamanFiltre;
            return View(siparisList);
        }

        public ActionResult SiparisOnay()   //kullanıcı
        {
            if (Session["Kullanici"] == null)
                return RedirectToAction("login", "Kullanici");

            var sepet = Session["Sepet"] as List<SepetItem> ?? new List<SepetItem>();

            if (!sepet.Any())
                return RedirectToAction("Sepetim", "Sepet");
            return View(sepet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SiparisOnay(FormCollection form) //formlarda gelen veriler, aynı imzada 2 action olamayacağı için ekledim
        {                                                                  //kullanıcı
            if (Session["Kullanici"] == null)
                return RedirectToAction("login", "Kullanici");
            int kullaniciId = (int)Session["Kullanici"];
            var sepet = Session["Sepet"] as List<SepetItem> ?? new List<SepetItem>();
            if (!sepet.Any())
                return RedirectToAction("Sepet");

            foreach (var item in sepet)
            {
                var urun = await db.Urun.FindAsync(item.UrunId);

                db.Siparis.Add(new Siparis
                {
                    K_Id = kullaniciId,
                    SaticiId = urun.SaticiId,
                    UrunId = item.UrunId,
                    Adet = (short)item.Adet,
                    SipTarih = DateTime.Now,
                    SipDurumu = "Onay Bekliyor"
                });
                urun.U_Stok -= 1;
                if (urun.U_Stok < 0) 
                    urun.U_Stok = 0;
            }
            await db.SaveChangesAsync();
            Session["Sepet"] = null;

            TempData["toastMesaj"] = "Siparişiniz başarıyla oluşturuldu.";
            TempData["toastTip"] = "basari";

            return RedirectToAction("siparislerim", "Siparis");
        }

        public async Task<ActionResult> siparislerim(int? sayfa) //kullanıcı
        {
            if (Session["Kullanici"] == null)
                return RedirectToAction("login", "Kullanici");

            int kullaniciId = (int)Session["Kullanici"];
            int sayfaNo = sayfa ?? 1;

            var siparisler = await db.Siparis.Where(x => x.K_Id == kullaniciId).OrderByDescending(x => x.SipTarih).ToListAsync();
            IPagedList<Siparis> siparisList = siparisler.ToPagedList(sayfaNo, 10);

            var guncelleme = new vtMetodlar();  
            await guncelleme.SiparisDurumGuncelle();

            return View(siparisList);
        }

        public async Task<ActionResult> siparis_kabul(int? sayfa) //satıcı
        {
            if (Session["Satici"] == null)
                return RedirectToAction("login", "Satici");

            int saticiId = (int)Session["Satici"];
            int sayfaNo = sayfa ?? 1;

            var siparisler = await db.Siparis.Where(x => x.SaticiId == saticiId && x.SipDurumu == "Onay Bekliyor")
                .OrderByDescending(x => x.SipTarih).ToListAsync();
            var siparisList = siparisler.ToPagedList(sayfaNo, 10);

            var satici = await db.Satici.FindAsync(saticiId);
            ViewBag.Satici_K_Adi = satici.Satici_K_Adi;
            return View(siparisList);
        }

        [HttpPost]
        public async Task<ActionResult> DurumGuncelle(int siparisId, string yeniDurum) //Satici (iptal veya onay->hazırlanıyor)
        {
            if (Session["Satici"] == null)
                return RedirectToAction("login", "Satici");

            int saticiId = (int)Session["Satici"];
            var siparis = await db.Siparis.FindAsync(siparisId);

            if (siparis!=null && siparis.SipId==siparisId)
            {
                siparis.SipDurumu = yeniDurum;
                var urun = await db.Urun.FindAsync(siparis.UrunId);
                if (yeniDurum=="İptal Edildi")
                {
                    urun.U_Stok += siparis.Adet;
                }
                await db.SaveChangesAsync();

                TempData["toastMesaj"] = "Sipariş durumu güncellendi.";
                TempData["toastTip"] = "basari";
            }
            else
            {
                TempData["toastMesaj"] = "Sipariş güncellenemedi.";
                TempData["toastTip"] = "hata";
            }

            if (await db.Siparis.AnyAsync(x => x.SaticiId == saticiId && x.SipDurumu == "Onay Bekliyor"))
            {
                Session["OnayBekleniyor"] = true;
            }
            else
            {
                Session["OnayBekleniyor"] = false;
            }

            var satici = await db.Satici.FindAsync(saticiId);
            ViewBag.Satici_K_Adi = satici.Satici_K_Adi;
            return RedirectToAction("siparis_kabul", "Siparis");
        }

        public async Task<ActionResult> siparis_goster(int id, string sipDurum, byte? zamanFiltre, int? sayfa) //satici
        {
            if (Session["Satici"] == null || (int)Session["Satici"]!=id)
                return RedirectToAction("login", "Satici");

            int sayfaNo = sayfa ?? 1;

            var siparisler = db.Siparis.Where(x => x.SaticiId == id);

            DateTime? zamanAraligi = null;
            switch (zamanFiltre)
            {
                case 1:
                    zamanAraligi = DateTime.Now.AddDays(-30);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
                case 2:
                    zamanAraligi = DateTime.Now.AddMonths(-3);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
                case 3:
                    zamanAraligi = DateTime.Now.AddYears(-1);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
            }
            if (!String.IsNullOrEmpty(sipDurum))
            {
                siparisler = siparisler.Where(x => x.SipDurumu == sipDurum);
            }
            var siparisListesi = await siparisler.OrderByDescending(x=>x.SipTarih).ToListAsync();
            IPagedList<Siparis> siparisList = siparisListesi.ToPagedList(sayfaNo, 10);

            var satici = await db.Satici.FindAsync(id);
            ViewBag.Satici_K_Adi = satici.Satici_K_Adi;
            ViewBag.SaticiId = id;
            ViewBag.SeciliZamanFiltre = zamanFiltre;
            ViewBag.SeciliDurum = sipDurum;
            var guncelleme = new vtMetodlar();
            await guncelleme.SiparisDurumGuncelle();

            return View(siparisList);
        }

        public async Task<ActionResult> Satici_sip_rapor(int id, string sipDurum, byte? zamanFiltre) //satici
        {
            if (Session["Satici"] == null || (int)Session["Satici"] != id)
                return new HttpStatusCodeResult(400);

            var siparisler = db.Siparis.Where(x => x.SaticiId == id);

            DateTime? zamanAraligi = null;
            switch (zamanFiltre)
            {
                case 1:
                    zamanAraligi = DateTime.Now.AddDays(-30);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
                case 2:
                    zamanAraligi = DateTime.Now.AddMonths(-3);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
                case 3:
                    zamanAraligi = DateTime.Now.AddYears(-1);
                    siparisler = siparisler.Where(x => x.SipTarih > zamanAraligi);
                    break;
            }
            if (!String.IsNullOrEmpty(sipDurum))
            {
                siparisler = siparisler.Where(x => x.SipDurumu == sipDurum);
            }
            var siparisListesi = await siparisler.OrderByDescending(x => x.SipTarih)
                .Include(x => x.Kullanici).Include(x => x.Urun).Include(x => x.Satici).ToListAsync();
            var raporListesi = siparisListesi.Select(x => new SiparisRaporModel
            {
                SipId = x.SipId,
                Satici_K_Adi = x.Satici.Satici_K_Adi,
                K_Adi = x.Kullanici.K_Adi,
                UrunAdi = x.Urun.UrunAdi,
                Adet = x.Adet,
                U_Fiyat = x.Urun.U_Fiyat,
                SipDurumu = x.SipDurumu,
                SipTarih = x.SipTarih
            }).ToList();
            if (raporListesi.Count()==0)
            {
                TempData["toastMesaj"] = "Veri içermeyen raporlar oluşturulamaz.";
                TempData["toastTip"] = "hata";
                return RedirectToAction("siparis_goster", "Siparis", new { id = id });
            }
            ReportDocument rapor = new ReportDocument();
            rapor.Load(Server.MapPath("~/Reports/satici_siparis_rapor.rpt"));
            rapor.SetDataSource(raporListesi);
            Response.Buffer = false;
            Response.ClearContent();

            Stream stream = rapor.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
            stream.Seek(0, SeekOrigin.Begin);
            return File(stream, "application/pdf", "siparis_raporu.pdf");
        }

        public async Task<ActionResult> Satici_aylik_sip_grafik(int id)
        {
            if (Session["Satici"] == null || (int)Session["Satici"] != id)
                return new HttpStatusCodeResult(400);

            var siparisler = db.Siparis.Where(x => x.SaticiId == id && x.SipDurumu!="İptal Edildi");
           
            var siparisListesi = await siparisler.OrderByDescending(x => x.SipTarih)
                .Include(x => x.Urun).Include(x => x.Satici).ToListAsync();
        var raporListesi = siparisListesi
        .GroupBy(x => new
    {
        x.SipTarih.Year,
        x.SipTarih.Month
    })
    .OrderBy(x => x.Key.Year)
    .ThenBy(x => x.Key.Month)
    .Select(x => new SiparisGrafikModel
    {
        Satici_K_Adi = x.First().Satici.Satici_K_Adi,
        Donem = $"{x.Key.Month}/{x.Key.Year}",
        SiparisSayisi = x.Count(),
        Adet = x.Sum(y => y.Adet),
        ToplamTutar = x.Sum(y => y.Adet * y.Urun.U_Fiyat)
    })
    .ToList();
            if (raporListesi.Count() == 0)
            {
                TempData["toastMesaj"] = "Veri içermeyen raporlar oluşturulamaz.";
                TempData["toastTip"] = "hata";
                return RedirectToAction("siparis_goster", "Siparis", new { id = id });
            }
            ReportDocument rapor = new ReportDocument();
            rapor.Load(Server.MapPath("~/Reports/satici_aylik_grafik.rpt"));
            rapor.SetDataSource(raporListesi);
            Response.Buffer = false;
            Response.ClearContent();

            Stream stream = rapor.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
            stream.Seek(0, SeekOrigin.Begin);
            return File(stream, "application/pdf", "siparis_grafik.pdf");
        }
    }
}