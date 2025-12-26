using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Belediye__Etkinlik_ve_Kurs_Yönetim_Sistemi.Models
{
    public class EventRegistration
    {

        [Key]
        public int Id { get; set; }  

        public int UserId { get; set; }
        public int EventId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("EventId")]
        public Event Event { get; set; }
    }
}
