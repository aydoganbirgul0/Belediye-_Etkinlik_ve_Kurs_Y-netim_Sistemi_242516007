using Belediye__Etkinlik_ve_Kurs_Yönetim_Sistemi.Models;
using Belediye__Etkinlik_ve_Kurs_Yönetim_Sistemi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Belediye__Etkinlik_ve_Kurs_Yönetim_Sistemi.Controllers
{
    public class AccountController : Controller
    {
        private readonly IGenericRepository<User> _userRepo;

        public AccountController(IGenericRepository<User> userRepo)
        {
            _userRepo = userRepo;

        }

        //Login sayfası
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string sifre)
        {
            var user = _userRepo
                .Find(u => u.Email == email && u.Sifre == sifre)
                .FirstOrDefault();

            if(user == null)
            {
                ViewBag.Error = "Email veya şifre hatalı";
                return View();
            }

            //Seesıon
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.AdSoyad);
            HttpContext.Session.SetString("UserRole", user.Rol);

            return RedirectToAction("Index", "Home");


        }


        // GET: Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        public IActionResult Register(User model)
        {
            // Aynı email var mı?
            var varMi = _userRepo
                .Find(u => u.Email == model.Email)
                .Any();

            if (varMi)
            {
                ViewBag.Error = "Bu email zaten kayıtlı";
                return View(model);
            }

            model.Rol = "User"; // default rol
            _userRepo.Add(model);

            // Kayıt sonrası direkt login yapalım
            HttpContext.Session.SetInt32("UserId", model.Id);
            HttpContext.Session.SetString("UserName", model.AdSoyad);
            HttpContext.Session.SetString("UserRole", model.Rol);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

    }
}
