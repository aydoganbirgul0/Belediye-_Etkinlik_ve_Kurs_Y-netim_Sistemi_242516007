using System;

namespace Belediye__Etkinlik_ve_Kurs_Yönetim_Sistemi.Models
{
    public class Event
    {
        public int Id { get; set; } // Primary Key

        public string Baslik { get; set; } // Etkinlik başlığı
        public string Aciklama { get; set; } // Açıklama (opsiyonel)
        public DateTime BaslangicTarihi { get; set; } // Başlangıç tarihi
        public DateTime BitisTarihi { get; set; } // Bitiş tarihi
        public int Kontenjan { get; set; } // Kaç kişi katılabilir
    }
}
