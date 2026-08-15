using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Antikam_Bursa.Models;

namespace Antikam_Bursa.Helpers
{
    public class vtMetodlar
    {
        private antikam_bursa_vtEntities db = new antikam_bursa_vtEntities();
        public async Task SiparisDurumGuncelle() //24 saat geçtikten sonra sipariş durumları değişecek
        {
            var guncellenecekSiparisler = await db.Siparis.Where(x => x.SipDurumu == "Hazırlanıyor" || x.SipDurumu =="Kargoda")
                .ToListAsync();

            foreach (var item in guncellenecekSiparisler)
            {
                if (item.SipDurumu=="Hazırlanıyor" && item.SipTarih <= DateTime.Now.AddHours(-24)) 
                {
                    item.SipDurumu = "Kargoda";
                }
                if (item.SipDurumu == "Kargoda" && item.SipTarih <= DateTime.Now.AddHours(-48)) 
                {
                    item.SipDurumu = "Teslim Edildi";
                }
            }
            await db.SaveChangesAsync();
        }


    }
}