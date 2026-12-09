using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using SistemaReparaciones.Data;
using SistemaReparaciones.Filters;
using SistemaReparaciones.Models;
namespace SistemaReparaciones.Controllers
{
    [SesionRequerida]
    public class EquiposController : Controller
    {
        private readonly EquipoRepository _repo = new EquipoRepository();
        private readonly UsuarioRepository _usuarios = new UsuarioRepository();

        private void CargarUsuarios()
        {
            var items = new List<SelectListItem> { new SelectListItem { Value = "0", Text = "-- Seleccione --" } };
            items.AddRange(_usuarios.Listar().Select(u => new SelectListItem { Value = u.UsuarioID.ToString(), Text = u.Nombre }));
            ViewBag.Usuarios = items;
        }

        public ActionResult Index() { return View(_repo.Listar()); }

        public ActionResult Crear()
        {
            CargarUsuarios();
            return View("Form", new Equipo());
        }

        public ActionResult Editar(int id)
        {
            var m = _repo.Obtener(id);
            if (m == null) return HttpNotFound();
            CargarUsuarios();
            return View("Form", m);
        }

        [HttpPost]
        public ActionResult Guardar(Equipo m)
        {
            if (!ModelState.IsValid) { CargarUsuarios(); return View("Form", m); }
            if (m.EquipoID == 0) _repo.Crear(m); else _repo.Modificar(m);
            TempData["ok"] = "Equipo guardado correctamente";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Borrar(int id)
        {
            try { _repo.Borrar(id); TempData["ok"] = "Equipo eliminado"; }
            catch (SqlException) { TempData["error"] = "No se puede eliminar: el equipo tiene reparaciones."; }
            return RedirectToAction("Index");
        }
    }
}
