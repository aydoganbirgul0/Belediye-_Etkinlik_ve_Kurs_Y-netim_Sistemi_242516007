using Belediye__Etkinlik_ve_Kurs_Yönetim_Sistemi.Repositories;
using Belediye__Etkinlik_ve_Kurs_Yönetim_Sistemi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace Belediye__Etkinlik_ve_Kurs_Yönetim_Sistemi.Controllers
{
    public class EventsController : Controller
    {
        private readonly IGenericRepository<Event> _eventRepo;
        private readonly IGenericRepository<EventRegistration> _eventRegistrationRepo;

        public EventsController(
            IGenericRepository<Event> eventRepo,
            IGenericRepository<EventRegistration> eventRegistrationRepo)
        {
            _eventRepo = eventRepo;
            _eventRegistrationRepo = eventRegistrationRepo;
        }

        // GET: Events/Index
        public IActionResult Index()
        {
            var events = _eventRepo.GetAll();
            return View(events);
        }

        // GET: Events/Create
        public IActionResult Create()
        {
            return View(); // Kategori yok
        }

        // POST: Events/Create
        [HttpPost]
        public IActionResult Create(Event model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _eventRepo.Add(model); // DB kaydı
            return RedirectToAction("Index");
        }

        // Event Kayıt Ol
        public IActionResult Register(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var ev = _eventRepo.GetById(id);
            if (ev == null)
                return NotFound();

            var kayitSayisi = _eventRegistrationRepo
                .Find(r => r.EventId == id)
                .Count();

            if (kayitSayisi >= ev.Kontenjan)
            {
                TempData["Error"] = "Kontenjan dolu!";
                return RedirectToAction("Index");
            }

            var varMi = _eventRegistrationRepo
                .Find(r => r.EventId == id && r.UserId == userId.Value)
                .Any();

            if (varMi)
            {
                TempData["Error"] = "Zaten kayıtlısınız!";
                return RedirectToAction("Index");
            }

            var kayit = new EventRegistration
            {
                EventId = id,
                UserId = userId.Value
            };

            _eventRegistrationRepo.Add(kayit);
            TempData["Success"] = "Kayıt başarılı!";

            return RedirectToAction("Index");
        }
    }
}
