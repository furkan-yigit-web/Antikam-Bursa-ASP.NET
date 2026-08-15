using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Antikam_Bursa.Models
{
    public class SiparisRaporModel
    {
        public int SipId { get; set; }
        public string Satici_K_Adi { get; set; }
        public string K_Adi { get; set; }
        public string UrunAdi { get; set; }
        public int Adet { get; set; }
        public decimal U_Fiyat { get; set; }
        public string SipDurumu { get; set; }
        public DateTime SipTarih { get; set; }
    }
}