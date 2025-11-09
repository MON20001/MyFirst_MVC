using FirstSA_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstSA_MVC.Controllers
{
    public class StudentsController : Controller
    {

        //Dependency Injection
        private readonly AppDbContext _db;
        public StudentsController(AppDbContext db)
        {
            _db = db;
        }


        //GET: Students/Index
        public IActionResult Index()
        {
            var data = _db.Students.ToList();
            return View(data);
        }


        //GET: Students/Create
        public IActionResult Create()
        {
            return View();
        }
        //POST: Students/Create
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _db.Students.Add(student);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                return View(student);
            }
        }


        //GET: Students/Edit
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var student = _db.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        //POST: Students/Edit
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                _db.Students.Update(student);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                return View(student);
            }
        }


        //GET: Students/Delete
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var student = _db.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        //POST: Students/Assignments
        public IActionResult Assignments(int id)
        {
            var data = _db.Assignments.Where(a => a.StudentId == id).ToList();
            return View(data);
        }
    }
}
