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
using System.IO;

namespace Antikam_Bursa.Controllers
{
    public class UrunController : Controller
    {
        private antikam_bursa_vtEntities db = new antikam_bursa_vtEntities();

        // GET: Urun
        public async Task<ActionResult> alisveris(int? sayfa, int? SaticiId, int? KategoriId, int? cinsiyet, string arama, string SiralamaYonu, decimal? minFiy, decimal? maxFiy, bool Donem1 = false, bool Donem2 = false, bool Donem3 = false, bool Donem4 = false)
        {
            var urunler = db.Urun.AsQueryable();

            //Eğer geri dön tuşuyla sayfaya ulaşıldı, filtreleme parametreleri gelmediyse
            bool hicParametreGelmedi = SaticiId == null && KategoriId == null && string.IsNullOrEmpty(SiralamaYonu) && minFiy == null && maxFiy == null
                && string.IsNullOrEmpty(arama) && sayfa==null && cinsiyet==null;

            if (hicParametreGelmedi)
            {
                SaticiId = Session["Filtre_SaticiId"] as int?;
                KategoriId = Session["Filtre_KategoriId"] as int?;
                SiralamaYonu = Session["Filtre_SiralamaYonu"] as string;
                minFiy = Session["Filtre_MinFiyat"] as decimal?;
                maxFiy = Session["Filtre_MaxFiyat"] as decimal?;
                sayfa = Session["Filtre_Sayfa"] as int?;
                arama = Session["Filtre_Arama"] as string;
                Donem1 = Session["Filtre_Donem1"] as bool? ?? false;
                Donem2 = Session["Filtre_Donem2"] as bool? ?? false;
                Donem3 = Session["Filtre_Donem3"] as bool? ?? false;
                Donem4 = Session["Filtre_Donem4"] as bool? ?? false;
                cinsiyet = Session["Filtre_Cinsiyet"] as int?;
                //as ile vermek her birinin başına if not null eklemekten kurtarır
            }
            else
            {
                // URL'den yeni bir filtre geldiyse, Session'ı güncelle
                Session["Filtre_SaticiId"] = SaticiId;
                Session["Filtre_KategoriId"] = KategoriId;
                Session["Filtre_SiralamaYonu"] = SiralamaYonu;
                Session["Filtre_Sayfa"] = sayfa ?? 1;
                Session["Filtre_Arama"] = arama;
                Session["Filtre_MinFiyat"] = minFiy;
                Session["Filtre_MaxFiyat"] = maxFiy;
                Session["Filtre_Donem1"] = Donem1;
                Session["Filtre_Donem2"] = Donem2;
                Session["Filtre_Donem3"] = Donem3;
                Session["Filtre_Donem4"] = Donem4;
                Session["Filtre_Cinsiyet"] = cinsiyet;
            }

            int sayfa_no = sayfa ?? 1;
            ViewBag.SeciliminFiy = minFiy;
            ViewBag.SecilimaxFiy = maxFiy;

            ViewBag.cinsiyet = cinsiyetListele(cinsiyet);

            if (cinsiyet.HasValue)
            {
                urunler = urunler.Where(x => x.U_Cinsiyet == cinsiyet);
            }

            //arama
            if (!string.IsNullOrWhiteSpace(arama))
            {
                urunler = urunler.Where(x => x.UrunAdi.Contains(arama) || x.U_Aciklama.Contains(arama)
                || x.Kategori.KategoriAdi.Contains(arama) || x.Donem.DonemAdi.Contains(arama) || x.Materyal.MateryalAdi.Contains(arama));
                ViewBag.aranan = arama;
            }

            //fiyat filtreleme burada yap
            if (minFiy.HasValue && maxFiy.HasValue && minFiy > maxFiy)
                ModelState.AddModelError("Fiyat", "Minimum fiyat, maximum fiyattan büyük olamaz.");
            else //fiyatlar doğru girildiyse
            {
                if (minFiy.HasValue)
                {
                    urunler = urunler.Where(x => x.U_Fiyat >= minFiy);
                }
                if (maxFiy.HasValue)
                {
                    urunler = urunler.Where(x => x.U_Fiyat <= maxFiy);
                }
                Session["Filtre_MinFiyat"] = minFiy;
                Session["Filtre_MaxFiyat"] = maxFiy;
            }

            var satici_list = await db.Satici.ToListAsync();
            ViewBag.SaticiId = new SelectList(satici_list, "SaticiId", "Satici_K_Adi", SaticiId);
            ViewBag.SeciliSaticiId = SaticiId;  // sayfalama linki için
            if (SaticiId != null)
                urunler = urunler.Where(x => x.SaticiId == SaticiId);

            ViewBag.KategoriId = new SelectList(db.Kategori, "KategoriId", "KategoriAdi", KategoriId);
            ViewBag.SeciliKategoriId = KategoriId; //sayfalama linki için
            if (KategoriId != null)
                urunler = urunler.Where(x => x.KategoriId == KategoriId);

            var SeciliDonemler = new List<int>();
            if (Donem1 == true) SeciliDonemler.Add(1);
            if (Donem2 == true) SeciliDonemler.Add(2);
            if (Donem3 == true) SeciliDonemler.Add(3);
            if (Donem4 == true) SeciliDonemler.Add(4);
            ViewBag.Donem1 = Donem1;
            ViewBag.Donem2 = Donem2;
            ViewBag.Donem3 = Donem3;
            ViewBag.Donem4 = Donem4;

            if (SeciliDonemler.Count > 0)
                urunler = urunler.Where(x => SeciliDonemler.Contains(x.DonemId));
            
            //fiyata göre sıralama
            var urunList = await urunler.ToListAsync();

            if (SiralamaYonu == "artan")
            {
                urunList = await urunler.OrderBy(x => x.U_Fiyat).ToListAsync();
            }
            else if (SiralamaYonu=="azalan")
            {
                urunList = await urunler.OrderByDescending(x => x.U_Fiyat).ToListAsync();
            }
            else
            {              
                urunList = await urunler.OrderBy(x => x.UrunId).ToListAsync();
            }
            ViewBag.SeciliSiralama = SiralamaYonu;
            IPagedList<Urun> urun = urunList.ToPagedList(sayfa_no, 6);

            if (!await urunler.AnyAsync())
                ViewBag.urunYok = "Aradığınız kriterde ürün bulunamadı.";

            return View(urun);
        }
        public ActionResult FiltreTemizle()
        {
            Session.Remove("Filtre_SaticiId");
            Session.Remove("Filtre_KategoriId");
            Session.Remove("Filtre_SiralamaYonu");
            Session.Remove("Filtre_MinFiyat");
            Session.Remove("Filtre_MaxFiyat");
            Session.Remove("Filtre_Arama");
            return RedirectToAction("alisveris");
        }

        // GET: Urun/Details/5
        public async Task<ActionResult> Details(int? id, bool favoridenGeldim = false)
        {
            ViewBag.FavoridenGeldim = favoridenGeldim;
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Urun urun = await db.Urun.FindAsync(id);
            if (urun == null)
            {
                return HttpNotFound();
            }

            if (Session["Kullanici"] != null)
            {
                int kullaniciId = (int)Session["Kullanici"];
                bool favoriMi = false;
                var favori = await db.Favori.FirstOrDefaultAsync(x => x.K_Id == kullaniciId && x.UrunId == id);
                if (favori != null)
                {
                    favoriMi = true;
                }
                ViewBag.FavoriMi = favoriMi;
            }
            return View(urun);
        }

        public async Task<ActionResult> urun_gor_adm(int? id, int? sayfa)
        {
            if (Session["Admin"] == null)
                return HttpNotFound();
            else
            {
                int sayfa_no = sayfa ?? 1;
                var urunList = await db.Urun.Where(u => u.SaticiId == id).ToListAsync();
                IPagedList<Urun> urun = urunList.ToPagedList(sayfa_no, 4);
                var satici_list = await db.Satici.ToListAsync();
                ViewBag.id = new SelectList(satici_list, "SaticiId", "Satici_K_Adi", id);
                ViewBag.SaticiId = new SelectList(satici_list, "SaticiId", "Satici_K_Adi");
                ViewBag.SeciliSaticiId = id;
                return View(urun);
            }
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

        public async Task<ActionResult> Urunlerim(int? id, int? sayfa)
        {
            if (Session["Satici"] == null || id == null)
            {
                return RedirectToAction("login", "Satici");
            }

                var satici = await db.Satici.FindAsync(id);
            if (satici==null)
            {
                return RedirectToAction("login", "Satici");
            }

            if ((int)Session["Satici"]!=id)
            {
                return new HttpStatusCodeResult(403);
            }
                ViewBag.Satici_K_Adi = satici.Satici_K_Adi;
                
                sayfa = sayfa ?? 1;
                var urunList = await db.Urun.Where(x => x.SaticiId == id).Include(u => u.Resimler).ToListAsync();
                var urunListem = urunList.ToPagedList((int)sayfa, 4);
                ViewBag.urunler = urunListem;

                return View(urunListem);
        }
    

        // GET: Urun/Create
        public async Task<ActionResult> Urun_kaydet(int id)
        {
            if (Session["Satici"] == null || (int)Session["Satici"] != id)
                return HttpNotFound();

            ViewBag.DonemId = new SelectList(db.Donem, "DonemId", "DonemAdi");
            ViewBag.KategoriId = new SelectList(db.Kategori, "KategoriId", "KategoriAdi");
            ViewBag.MateryalId = new SelectList(db.Materyal, "MateryalId", "MateryalAdi");
           // ViewBag.SaticiId = id;
        
            ViewBag.U_Cinsiyet = cinsiyetListele();
            var urun = new Urun { SaticiId = id };
            var satici = await db.Satici.FindAsync(id);
            ViewBag.Satici_K_Adi = satici.Satici_K_Adi;
            return View(urun);
        }

        // POST: Urun/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Urun_kaydet(Urun urun, IEnumerable<HttpPostedFileBase> Gorseller, int? KapakIndex)
        {
            ViewBag.DonemId = new SelectList(db.Donem, "DonemId", "DonemAdi", urun.DonemId);
            ViewBag.KategoriId = new SelectList(db.Kategori, "KategoriId", "KategoriAdi", urun.KategoriId);
            ViewBag.MateryalId = new SelectList(db.Materyal, "MateryalId", "MateryalAdi", urun.MateryalId);
            ViewBag.SaticiId = new SelectList(db.Satici, "SaticiId", "Satici_K_Adi", urun.SaticiId);

            ViewBag.U_Cinsiyet = cinsiyetListele();

            var satici = await db.Satici.FindAsync(Session["Satici"]);
            ViewBag.Satici_K_Adi = satici.Satici_K_Adi;
            if (satici == null)
                return HttpNotFound();

            if (ModelState.IsValid)
            {
                db.Urun.Add(urun);
                await db.SaveChangesAsync();  // UrunId burada oluşur

                if (Gorseller.Any(x => x != null && x.ContentLength > 0))
                {
                    if (Gorseller.Count() > 12)
                    {
                        ViewBag.HataMsj = "En fazla 12 adet görsel yükleyebilirsiniz.";
                        return View(urun);
                    }
                    
                    int index = 0;
                    const int MaksimumBoyutByte = 4194304;

                        foreach (var dosya in Gorseller)
                        {
                            if (dosya != null && dosya.ContentLength > 0)
                            {
                                if (dosya.ContentLength <= MaksimumBoyutByte)
                                {
                                    string uzanti = Path.GetExtension(dosya.FileName);
                                    if (uzanti == ".jpg" || uzanti == ".jpeg" || uzanti == ".png")
                                    {
                                        string dosyaAdi = Guid.NewGuid() + Path.GetExtension(dosya.FileName);
                                        //guid dosyaya eşsiz bir isim veriyor
                                        string yol = Path.Combine(Server.MapPath("~/Content/images/urun_resimleri"), dosyaAdi);
                              //path.combine verilen yol ile dosya adını otomatik birleştiriyor "/" veya "\" sorunu ortadan kalkar
                                        dosya.SaveAs(yol);

                                        var resim = new Resimler
                                        {
                                            UrunId = urun.UrunId,
                                            ResimAdi = "/Content/images/urun_resimleri/" + dosyaAdi,
                                            Kapakmi = (index == KapakIndex) //index kapakindexe eşitse true olacak
                                        };

                                        db.Resimler.Add(resim);
                                        index++;
                                    }
                                    else
                                    {
                                        ViewBag.HataMsj = "Dosyalar jpg, jpeg veya png formatında olmalı.";
                                        return View(urun);
                                    }
                                }
                                else
                                {
                                    ViewBag.HataMsj = "Dosya boyutu en fazla 4 mb olmalı.";
                                    return View(urun);
                                }
                            }
                            else
                            {
                                ViewBag.HataMsj = "Dosya yüklenemedi, bir hata oluştu.";
                                return View(urun);
                            }
                       
                        }
                    await db.SaveChangesAsync();
                    TempData["toastMesaj"] = "Ürün kaydedildi.";
                    TempData["toastTip"] = "basari";
                }
                else /*görsel yüklenmediyse */
                {
                    TempData["toastMesaj"] = "Ürün resimsiz olarak kaydedildi.";
                    TempData["toastTip"] = "basari";
                }
                
                return RedirectToAction("Urunlerim","Urun", new { id = urun.SaticiId });
            }
            else
            {
                ViewBag.toastMesaj = "Ürün kaydedilemedi, bir sorun oluştu."; 
                ViewBag.toastTip = "hata";
            }

            return View(urun);
        }

        public async Task<ActionResult> Urun_guncelle(int id)
        {
            var urun = await db.Urun.FindAsync(id);

            ViewBag.DonemId = new SelectList(db.Donem, "DonemId", "DonemAdi", urun.DonemId);
            ViewBag.KategoriId = new SelectList(db.Kategori, "KategoriId", "KategoriAdi", urun.KategoriId);
            ViewBag.MateryalId = new SelectList(db.Materyal, "MateryalId", "MateryalAdi", urun.MateryalId);
            ViewBag.U_Cinsiyet = cinsiyetListele(urun.U_Cinsiyet); 

            var mevcutResimler = await db.Resimler.Where(r => r.UrunId == id).ToListAsync();
            ViewBag.MevcutResimler = mevcutResimler;

            var satici = await db.Satici.FindAsync(Session["Satici"]);
            ViewBag.Satici_K_Adi = satici.Satici_K_Adi;

            return View(urun);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Urun_guncelle(Urun urun, IEnumerable<HttpPostedFileBase> Gorseller, int? KapakResimId, int[] SilinecekResimler)
        {
            if (ModelState.IsValid)
            {
                var dbUrun = await db.Urun.FindAsync(urun.UrunId);
                if (dbUrun == null)
                    return HttpNotFound();

                // ürün bilgilerini güncelle
                dbUrun.UrunAdi = urun.UrunAdi;
                dbUrun.DonemId = urun.DonemId;
                dbUrun.KategoriId = urun.KategoriId;
                dbUrun.MateryalId = urun.MateryalId;
                dbUrun.U_Cinsiyet = urun.U_Cinsiyet;
                dbUrun.U_Renk = urun.U_Renk;
                dbUrun.U_Fiyat = urun.U_Fiyat;
                dbUrun.U_Aciklama = urun.U_Aciklama;
                dbUrun.U_Stok = urun.U_Stok;

                // işaretlenen eski görselleri sil
                if (SilinecekResimler != null && SilinecekResimler.Length > 0)
                {
                    var silinecekler = await db.Resimler
                        .Where(r => SilinecekResimler.Contains(r.ResimId) && r.UrunId == urun.UrunId)
                        .ToListAsync();

                    foreach (var resim in silinecekler)
                    {
                        string tamYol = Server.MapPath("~" + resim.ResimAdi);
                        if (System.IO.File.Exists(tamYol))
                            System.IO.File.Delete(tamYol);

                        db.Resimler.Remove(resim);
                    }
                }

                // yeni görselleri ekle
                if (Gorseller != null && Gorseller.Any())
                {
                    if (Gorseller.Count() > 12)
                    {
                        ViewBag.HataMsj = "En fazla 12 adet görsel yükleyebilirsiniz";
                    }
                    else
                    {
                        const int MaksimumBoyutByte = 4194304;
                        foreach (var dosya in Gorseller)
                        {
                            if (dosya != null && dosya.ContentLength > 0)
                            {
                                if (dosya.ContentLength <= MaksimumBoyutByte)
                                {
                                    string uzanti = Path.GetExtension(dosya.FileName);
                                    if (uzanti == ".jpg" || uzanti == ".jpeg" || uzanti == ".png")
                                    {
                                        string dosyaAdi = Guid.NewGuid() + uzanti;
                                        string yol = Path.Combine(Server.MapPath("~/Content/images/urun_resimleri"), dosyaAdi);
                                        dosya.SaveAs(yol);

                                        db.Resimler.Add(new Resimler
                                        {
                                            UrunId = urun.UrunId,
                                            ResimAdi = "/Content/images/urun_resimleri/" + dosyaAdi,
                                            Kapakmi = false
                                        });
                                    }
                                    else
                                    {
                                        ViewBag.HataMsj = "Dosyalar jpg, jpeg veya png formatında olmalı";
                                    }
                                }
                                else
                                {
                                    ViewBag.HataMsj = "Dosya boyutu en fazla 4 mb olmalı";
                                }
                            }
                        }
                    }
                }

                await db.SaveChangesAsync();

                // kapak resmini ayarla (varsa yeni seçim)
                if (KapakResimId.HasValue)
                {
                    var tumResimler = await db.Resimler
                        .Where(r => r.UrunId == urun.UrunId)
                        .ToListAsync();

                    foreach (var resim in tumResimler)
                        resim.Kapakmi = (resim.ResimId == KapakResimId.Value);

                    await db.SaveChangesAsync();
                }
                TempData["toastMesaj"] = "Ürün güncellendi.";
                TempData["toastTip"] = "basari";

                return RedirectToAction("Urun_guncelle", new { id = urun.UrunId });
            }

            // ModelState geçersizse dropdown'ları tekrar doldur
            ViewBag.DonemId = new SelectList(db.Donem, "DonemId", "DonemAdi", urun.DonemId);
            ViewBag.KategoriId = new SelectList(db.Kategori, "KategoriId", "KategoriAdi", urun.KategoriId);
            ViewBag.MateryalId = new SelectList(db.Materyal, "MateryalId", "MateryalAdi", urun.MateryalId);
            ViewBag.U_Cinsiyet = cinsiyetListele(urun.U_Cinsiyet);
            ViewBag.MevcutResimler = await db.Resimler.Where(r => r.UrunId == urun.UrunId).ToListAsync();

            ViewBag.toastMesaj = "Ürün güncellenemedi.";
            ViewBag.toastTip = "hata";

            var satici = await db.Satici.FindAsync(Session["Satici"]);
            ViewBag.Satici_K_Adi = satici.Satici_K_Adi;

            return View(urun);
        }

        // GET: Urun/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Urun urun = await db.Urun.FindAsync(id);
            if (urun == null)
            {
                return HttpNotFound();
            }
            return View(urun);
        }

        // POST: Urun/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            if (Session["Admin"] == null && Session["Satici"] == null)
            {
                return new HttpStatusCodeResult(403); //forbidden
            }

            Urun urun = await db.Urun.FindAsync(id);
            if (urun == null)
            {
                return HttpNotFound();
            }

            if (Session["Satici"] != null && urun.SaticiId != (int)Session["Satici"])
            {
                return new HttpStatusCodeResult(403);
            }

            bool sipKontrol = await db.Siparis.AnyAsync(x => x.UrunId == id);
            bool favKontrol = await db.Favori.AnyAsync(x => x.UrunId == id);
            bool silmeEngeli = sipKontrol || favKontrol;

            if (silmeEngeli)
            {
                //TempData["toastMesaj"] = "Sipariş veya favori kayıtlarında bulunan ürünler silinemez.";
                //TempData["toastTip"] = "hata";
                // HttpStatusCodeResult return edildiğinde bazı durumlarda TempData çalışmıyor, json return etmek gerekli

                return Json(new { basarili = false, mesaj = "Sipariş veya favori kayıtlarında bulunan ürünler silinemez." });
            }
            else
            {
                db.Urun.Remove(urun);
                await db.SaveChangesAsync();
                return Json(new { basarili = true, mesaj = "Ürün silindi." });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
