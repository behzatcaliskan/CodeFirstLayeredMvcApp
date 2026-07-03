using Microsoft.AspNetCore.Mvc;
using projectcf.Data.Data;

namespace projectcfUI.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext dbcontext;

        public AdminController(ApplicationDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string kullaniciAdi, string sifre)
        {
            if (kullaniciAdi == "admin" && sifre == "1234")
            {
                HttpContext.Session.SetString("AdminGiris", "true");
                return RedirectToAction("Index", "Admin");
            }

            ViewBag.Hata = "Kullanıcı adı veya şifre hatalı";
            return View();
        }

        public IActionResult Index()
        {
            string girisDurumu = HttpContext.Session.GetString("AdminGiris");

            if (girisDurumu != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            ViewBag.PersonelSayisi = dbcontext.Personels.Count();
            ViewBag.DepartmanSayisi = dbcontext.Departmans.Count();

            if (dbcontext.Personels.Any())
            {
                ViewBag.OrtalamaYas = dbcontext.Personels.Average(x => x.Yas);
            }
            else
            {
                ViewBag.OrtalamaYas = 0;
            }

            return View();
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Remove("AdminGiris");
            return RedirectToAction("Login", "Admin");
        }
    }
}