using System.Web.Mvc;
using SistemaReparaciones.Filters;
namespace SistemaReparaciones.Controllers
{
    [SesionRequerida]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}
