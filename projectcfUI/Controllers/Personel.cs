using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projectcf.Data.Data;
using projectcf.Model;

namespace projectcfUI.Controllers
{
    public class PersonelController : Controller
    {
        private readonly ApplicationDbContext dbcontext;

        public PersonelController(ApplicationDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public IActionResult Index()
        {
            var result = dbcontext.Personels
                .Include(x => x.Departman)
                .ToList();

            return View(result);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Personel personel)
        {
            dbcontext.Personels.Add(personel);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var personel = dbcontext.Personels
                .Include(x => x.Departman)
                .FirstOrDefault(x => x.PersonelNo == id);

            if (personel == null)
            {
                return NotFound();
            }

            return View(personel);
        }

        public IActionResult Edit(int id)
        {
            var personel = dbcontext.Personels
                .FirstOrDefault(x => x.PersonelNo == id);

            if (personel == null)
            {
                return NotFound();
            }

            return View(personel);
        }

        [HttpPost]
        public IActionResult Edit(Personel personel)
        {
            dbcontext.Personels.Update(personel);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var personel = dbcontext.Personels
                .Include(x => x.Departman)
                .FirstOrDefault(x => x.PersonelNo == id);

            if (personel == null)
            {
                return NotFound();
            }

            return View(personel);
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var personel = dbcontext.Personels
                .FirstOrDefault(x => x.PersonelNo == id);

            if (personel != null)
            {
                dbcontext.Personels.Remove(personel);
                dbcontext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}