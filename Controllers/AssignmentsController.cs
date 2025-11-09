using FirstSA_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstSA_MVC.Controllers
{
    public class AssignmentsController : Controller
    {

        //Dependency Injection
        private readonly AppDbContext _db;
        public AssignmentsController(AppDbContext db)
        {
            _db = db;
        }


        //GET: Assignments/Index
        public IActionResult Index()
        {
            var data = _db.Assignments.ToList();
            return View(data);
        }


        //GET: Assignments/Create
        public IActionResult Create()
        {
            return View();
        }
        //POST: Assignments/Create
        [HttpPost]
        public IActionResult Create(Assignment assignment)
        {
            if (ModelState.IsValid)
            {
                _db.Assignments.Add(assignment);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
      ;
            return View(assignment);
        }


        //GET: Assignments/Edit/{id}
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var data = _db.Assignments.Find(id);
            if (data == null)
            {
                return NotFound();
            }
            return View(data);
        }
        //POST: Assignments/Edit/{id}
        [HttpPost]
        public IActionResult Edit(Assignment assignment)
        {
            if (ModelState.IsValid)
            {
                _db.Assignments.Update(assignment);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(assignment);
        }


        //GET: Assignments/Delete/{id}
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var data = _db.Assignments.Find(id);
            if (data == null)
            {
                return NotFound();
            }
            return View(data);
        }



    }
}
