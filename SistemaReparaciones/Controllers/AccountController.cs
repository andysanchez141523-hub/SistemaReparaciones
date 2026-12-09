using System;
using System.Web.Mvc;
using SistemaReparaciones.Data;
using SistemaReparaciones.Models;
using static SistemaReparaciones.Data.Database;
namespace SistemaReparaciones.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public ActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public ActionResult Login(LoginViewModel m)
        {
            if (!ModelState.IsValid) return View(m);
            bool ok = Convert.ToInt32(Escalar("sp_Admin_Login", P("@Usuario", m.Usuario), P("@Clave", m.Clave))) > 0;
            if (!ok)
            {
                ModelState.AddModelError("", "Usuario o contraseña incorrectos");
                return View(m);
            }
            Session["admin"] = m.Usuario;
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }
    }
}
