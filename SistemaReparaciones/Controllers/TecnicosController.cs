using System.Data.SqlClient;
using System.Web.Mvc;
using SistemaReparaciones.Data;
using SistemaReparaciones.Filters;
using SistemaReparaciones.Models;
namespace SistemaReparaciones.Controllers
{
    [SesionRequerida]
    public class TecnicosController : Controller
    {
        private readonly TecnicoRepository _repo = new TecnicoRepository();

        public ActionResult Index() { return View(_repo.Listar()); }
        public ActionResult Crear() { return View("Form", new Tecnico()); }

        public ActionResult Editar(int id)
        {
            var m = _repo.Obtener(id);
            if (m == null) return HttpNotFound();
            return View("Form", m);
        }

        [HttpPost]
        public ActionResult Guardar(Tecnico m)
        {
            if (!ModelState.IsValid) return View("Form", m);
            if (m.TecnicoID == 0) _repo.Crear(m); else _repo.Modificar(m);
            TempData["ok"] = "Técnico guardado correctamente";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Borrar(int id)
        {
            try { _repo.Borrar(id); TempData["ok"] = "Técnico eliminado"; }
            catch (SqlException) { TempData["error"] = "No se puede eliminar: el técnico tiene asignaciones."; }
            return RedirectToAction("Index");
        }
    }
}
