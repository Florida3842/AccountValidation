using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication22.Models;

namespace WebApplication22.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                return Content("Ok");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult CheckUsername(string username)
        {
            if (username?.ToLower() == "admin")
            {
                return Json($"Имя пользователя {username} недоступно");
            }
            return Json(true);
        }
    }
}
