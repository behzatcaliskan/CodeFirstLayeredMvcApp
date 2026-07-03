using Microsoft.AspNetCore.Mvc;
using projectcf.Data.Data;
using projectcf.Model.viewModel;

namespace projectcfUI.Controllers
{
    public class RaporController : Controller
    {
        private readonly ApplicationDbContext dbcontext;

        public RaporController(ApplicationDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public IActionResult Index()
        {
            string girisDurumu = HttpContext.Session.GetString("AdminGiris");

            if (girisDurumu != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            ViewBag.ToplamPersonel = dbcontext.Personels.Count();
            ViewBag.ToplamDepartman = dbcontext.Departmans.Count();
            ViewBag.ToplamCalisanSayisi = dbcontext.Departmans.Sum(x => x.CalisanSayisi);

            return View();
        }

      
        public IActionResult PersonelDepartmanRaporu()
        {
            string girisDurumu = HttpContext.Session.GetString("AdminGiris");

            if (girisDurumu != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            var result = from p in dbcontext.Personels
                         join d in dbcontext.Departmans
                         on p.DepartmanNo equals d.DepartmanNo
                         select new personellistview
                         {
                             PersonelNo = p.PersonelNo,
                             AdSoyad = p.AdSoyad,
                             Yas = p.Yas,
                             Meslek = p.Meslek,
                             DepartmanAdi = d.DepartmanAdi,
                             Aciklama = d.Aciklama
                         };

            return View(result.ToList());
        }

     
        public IActionResult DepartmanPersonelSayisi()
        {
            string girisDurumu = HttpContext.Session.GetString("AdminGiris");

            if (girisDurumu != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            var result = from d in dbcontext.Departmans
                         join p in dbcontext.Personels
                         on d.DepartmanNo equals p.DepartmanNo into personelGrubu
                         select new DepartmanPersonelSayisiViewModel
                         {
                             DepartmanNo = d.DepartmanNo,
                             DepartmanAdi = d.DepartmanAdi,
                             CalisanSayisi = d.CalisanSayisi,
                             KayitliPersonelSayisi = personelGrubu.Count()
                         };

            return View(result.ToList());
        }

      
        public IActionResult MeslekRaporu()
        {
            string girisDurumu = HttpContext.Session.GetString("AdminGiris");

            if (girisDurumu != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            var result = from p in dbcontext.Personels
                         group p by p.Meslek into meslekGrubu
                         select new MeslekRaporViewModel
                         {
                             Meslek = meslekGrubu.Key,
                             PersonelSayisi = meslekGrubu.Count()
                         };

            return View(result.ToList());
        }

    
        public IActionResult DepartmanYasOrtalamasi()
        {
            string girisDurumu = HttpContext.Session.GetString("AdminGiris");

            if (girisDurumu != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            var result = dbcontext.Personels
                .Select(p => new NormalPersonelViewModel
                {
                    PersonelNo = p.PersonelNo,
                    AdSoyad = p.AdSoyad,
                    Yas = p.Yas,
                    Meslek = p.Meslek
                })
                .ToList();

            return View(result);
        }

   
        public IActionResult OtuzYasUstuPersoneller()
        {
            string girisDurumu = HttpContext.Session.GetString("AdminGiris");

            if (girisDurumu != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            var result = from p in dbcontext.Personels
                         join d in dbcontext.Departmans
                         on p.DepartmanNo equals d.DepartmanNo
                         where p.Yas >= 30
                         select new OtuzYasUstuPersonelViewModel
                         {
                             AdSoyad = p.AdSoyad,
                             Yas = p.Yas,
                             Meslek = p.Meslek,
                             DepartmanAdi = d.DepartmanAdi
                         };

            return View(result.ToList());
        }
    }
}