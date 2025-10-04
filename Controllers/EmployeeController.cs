using Microsoft.AspNetCore.Mvc;
using assignmenteighteen.Models;

namespace assignmenteighteen.Controllers
{
    public class EmployeeController : Controller
    {
        private static List<Employee> employees = new();

        public IActionResult Index()
        {
            return View(employees);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee e)
        {
            if (ModelState.IsValid)
            {
                e.Id = employees.Count > 0 ? employees.Max(x => x.Id) + 1 : 1;
                employees.Add(e);
                return RedirectToAction("Index");
            }
            return View(e);
        }

        public IActionResult Edit(int id)
        {
            var e = employees.FirstOrDefault(x => x.Id == id);
            return View(e);
        }

        [HttpPost]
        public IActionResult Edit(Employee e)
        {
            var existing = employees.FirstOrDefault(x => x.Id == e.Id);
            if (existing != null)
            {
                existing.EmployeeName = e.EmployeeName;
                existing.Department = e.Department;
            }
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var e = employees.FirstOrDefault(x => x.Id == id);
            return View(e);
        }

        public IActionResult Delete(int id)
        {
            var e = employees.FirstOrDefault(x => x.Id == id);
            return View(e);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var e = employees.FirstOrDefault(x => x.Id == id);
            if (e != null) employees.Remove(e);
            return RedirectToAction("Index");
        }
    }
}
