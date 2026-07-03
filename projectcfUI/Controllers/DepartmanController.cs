using Microsoft.AspNetCore.Mvc;
using projectcf.Data.Data;

namespace projectcfUI.Controllers
{
    public class DepartmanController : Controller
    {
        private readonly ApplicationDbContext dbcontext;

        public DepartmanController(ApplicationDbContext dbcontext)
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

            var departmanlar = dbcontext.Departmans.ToList();

            return View(departmanlar);
        }

        [HttpGet]
        public IActionResult Create()
        {
            string girisDurumu = HttpContext.Session.GetString("AdminGiris");

            if (girisDurumu != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Create(projectcf.Model.Departman departman)
        {
            dbcontext.Departmans.Add(departman);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            string girisDurumu = HttpContext.Session.GetString("AdminGiris");

            if (girisDurumu != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            var departman = dbcontext.Departmans.Find(id);

            if (departman == null)
            {
                return NotFound();
            }

            return View(departman);
        }

        [HttpPost]
        public IActionResult Edit(projectcf.Model.Departman departman)
        {
            dbcontext.Departmans.Update(departman);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            string girisDurumu = HttpContext.Session.GetString("AdminGiris");

            if (girisDurumu != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            var departman = dbcontext.Departmans.Find(id);

            if (departman == null)
            {
                return NotFound();
            }

            return View(departman);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var departman = dbcontext.Departmans.Find(id);

            if (departman != null)
            {
                dbcontext.Departmans.Remove(departman);
                dbcontext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}