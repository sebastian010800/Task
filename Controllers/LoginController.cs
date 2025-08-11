using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System;
using System.Web.Mvc;
using Task.Models;
using Task.Services;

namespace Task.Controllers
{
    public class LoginController : Controller
    {
        private UserService UserService = new UserService();

        public ActionResult Index()
        {
            return View("~/Views/Auth/Login.cshtml");
        }
        // POST: Login/Create
        [HttpPost]
        public ActionResult Login(LoginModel login)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Auth/Login.cshtml", login);
            }

            var user = UserService.Authenticate(login);
            if (user != null)
            {
                Session["UserEmail"] = user.email;
                return RedirectToAction("Index", "Task");
            }

            ViewBag.Error = "Correo o contraseña inválidos";
            return View("~/Views/Auth/Login.cshtml", login);
        }


        // GET: Login/Edit/5
        public ActionResult Register()
        {
            return View("~/Views/Auth/Register.cshtml");
        }
        // POST: Login/Edit/5
        [HttpPost]
        public ActionResult Register(UserModel user)
        {
            try
            {
                UserService.addUser(user);
                return RedirectToAction("Index");
            }
            catch
            {
                Console.WriteLine("Error in Register");
                return View("Index");
            }
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Login"); 
        }

    }
}
