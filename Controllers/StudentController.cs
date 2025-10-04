using Microsoft.AspNetCore.Mvc;
using assignmenteighteen.Models;

namespace assignmenteighteen.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> students = new();

        public IActionResult Index()
        {
            return View(students);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student s)
        {
            if (ModelState.IsValid)
            {
                s.Id = students.Count > 0 ? students.Max(x => x.Id) + 1 : 1;
                students.Add(s);
                return RedirectToAction("Index");
            }
            return View(s);
        }

        public IActionResult Edit(int id)
        {
            var s = students.FirstOrDefault(x => x.Id == id);
            return View(s);
        }

        [HttpPost]
        public IActionResult Edit(Student s)
        {
            var existing = students.FirstOrDefault(x => x.Id == s.Id);
            if (existing != null)
            {
                existing.StudentName = s.StudentName;
                existing.Age = s.Age;
                existing.Course = s.Course;
            }
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var s = students.FirstOrDefault(x => x.Id == id);
            return View(s);
        }

        public IActionResult Delete(int id)
        {
            var s = students.FirstOrDefault(x => x.Id == id);
            return View(s);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var s = students.FirstOrDefault(x => x.Id == id);
            if (s != null) students.Remove(s);
            return RedirectToAction("Index");
        }
    }
}
