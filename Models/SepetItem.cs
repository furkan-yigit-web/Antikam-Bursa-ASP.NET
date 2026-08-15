using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Antikam_Bursa.Models
{
    public class SepetItem
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; }
        public decimal BirimFiyat { get; set; }
        public int Adet { get; set; }
        public string ResimYolu { get; set; }
        public string SaticiAdi { get; set; }
        public decimal ToplamFiyat => BirimFiyat * Adet; //otomatik hesaplıyor
    }
}