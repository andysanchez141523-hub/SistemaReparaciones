using System.Web.Mvc;
using System.Web.Routing;
namespace SistemaReparaciones.Filters
{
    /// Si no hay sesión iniciada, redirige al Login.
    public class SesionRequeridaAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Session["admin"] == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Account", action = "Login" }));
            }
        }
    }
}
