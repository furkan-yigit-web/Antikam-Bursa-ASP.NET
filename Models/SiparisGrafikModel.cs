using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Antikam_Bursa.Models
{
    public class SiparisGrafikModel
    {
        public string Satici_K_Adi { get; set; }
        public string Donem { get; set; }
        public int SiparisSayisi { get; set; }
        public int Adet { get; set; }
        public decimal ToplamTutar { get; set; }
    }
}