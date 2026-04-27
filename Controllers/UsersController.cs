using Microsoft.AspNetCore.Mvc;
using mvc_task2.Data;
using mvc_task2.Models;

namespace mvc_task2.Controllers
{
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext context;
        public UsersController(ApplicationDbContext _context)
        {
            context = _context;
        }
        public IActionResult Index()
        {
            var inActiveUsers = context.Users.Where(x => x.IsActive == false).ToList();
            return View(inActiveUsers);
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(User user)
        {
            context.Users.Add(user);
            context.SaveChanges();
            return RedirectToAction(nameof(Login));

        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(User user)
        {
            var checkUser = context.Users.Where(x => x.UserName == user.UserName && x.Password == user.Password);
            if (checkUser.Any()) 
            {
                return RedirectToAction("Index", "Users"); 
            }
            ViewBag.ErrorMessage = "Invalid username or password"; 
            return View(user); 
        }

        public IActionResult IsActive(Guid id )
        {
            var u = context.Users.Find(id);
            if (u != null)
            {
                u.IsActive = true;
                context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
