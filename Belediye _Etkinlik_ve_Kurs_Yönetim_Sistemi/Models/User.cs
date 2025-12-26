namespace Belediye__Etkinlik_ve_Kurs_Yönetim_Sistemi.Models
{
    public class User
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }

        public string Email { get; set; }

        public string Sifre { get; set; }

        public string Rol { get; set; }

    }
}
