using Microsoft.AspNetCore.Mvc;
using assignmenteighteen.Models;

namespace assignmenteighteen.Controllers
{
    public class UserController : Controller
    {
        private static List<User> users = new();

        public IActionResult Index()
        {
            return View(users);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(User u)
        {
            if (ModelState.IsValid)
            {
                u.Id = users.Count > 0 ? users.Max(x => x.Id) + 1 : 1;
                users.Add(u);
                return RedirectToAction("Index");
            }
            return View(u);
        }

        public IActionResult Edit(int id)
        {
            var u = users.FirstOrDefault(x => x.Id == id);
            return View(u);
        }

        [HttpPost]
        public IActionResult Edit(User u)
        {
            var existing = users.FirstOrDefault(x => x.Id == u.Id);
            if (existing != null)
            {
                existing.UserName = u.UserName;
                existing.Email = u.Email;
            }
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var u = users.FirstOrDefault(x => x.Id == id);
            return View(u);
        }

        public IActionResult Delete(int id)
        {
            var u = users.FirstOrDefault(x => x.Id == id);
            return View(u);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var u = users.FirstOrDefault(x => x.Id == id);
            if (u != null) users.Remove(u);
            return RedirectToAction("Index");
        }
    }
}
