namespace Belediye__Etkinlik_ve_Kurs_Yönetim_Sistemi.Models
{
    public class Category
    {
        public int Id { get; set; }       
        public string Ad { get; set; }       
       
        public ICollection<Event> Events { get; set; }
    }
}
