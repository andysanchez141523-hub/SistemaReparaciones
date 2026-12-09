using System.Data.SqlClient;
using System.Web.Mvc;
using SistemaReparaciones.Data;
using SistemaReparaciones.Filters;
using SistemaReparaciones.Models;
namespace SistemaReparaciones.Controllers
{
    [SesionRequerida]
    public class UsuariosController : Controller
    {
        private readonly UsuarioRepository _repo = new UsuarioRepository();

        public ActionResult Index() { return View(_repo.Listar()); }
        public ActionResult Crear() { return View("Form", new Usuario()); }

        public ActionResult Editar(int id)
        {
            var m = _repo.Obtener(id);
            if (m == null) return HttpNotFound();
            return View("Form", m);
        }

        [HttpPost]
        public ActionResult Guardar(Usuario m)
        {
            if (!ModelState.IsValid) return View("Form", m);
            if (m.UsuarioID == 0) _repo.Crear(m); else _repo.Modificar(m);
            TempData["ok"] = "Usuario guardado correctamente";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Borrar(int id)
        {
            try { _repo.Borrar(id); TempData["ok"] = "Usuario eliminado"; }
            catch (SqlException) { TempData["error"] = "No se puede eliminar: el usuario tiene equipos asociados."; }
            return RedirectToAction("Index");
        }
    }
}
