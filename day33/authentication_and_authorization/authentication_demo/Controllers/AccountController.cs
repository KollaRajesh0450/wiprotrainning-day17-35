using Microsoft.AspNetCore.Mvc;
using authentication_demo.Models;
using authentication_demo.Data;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace authentication_demo.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly LoginContext _context;

        public AccountController(LoginContext context)
        {
            _context = context;
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                var allUsers = _context.Users.ToList();
                Console.WriteLine("Users in DB: " + allUsers.Count);

                var user = _context.Users
                    .FirstOrDefault(u => u.Username == model.Username && u.Password == model.Password);

                if (user != null)
                {
                    return RedirectToAction("Success");
                }
                else
                {
                    ViewBag.Message = $"Invalid login.";
                }
            }
            return View(model);
        }


        public IActionResult Success()
        {
            return View();
        }
    }
}
