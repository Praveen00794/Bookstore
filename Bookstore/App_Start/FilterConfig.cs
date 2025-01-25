using System.Web;
using System.Web.Mvc;

namespace Bookstore
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            //filters.Add(new AuthorizeAttribute());
        }
       
    }
    public class SessionExpireAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            HttpContext context = HttpContext.Current;
            if(HttpContext.Current.Session["Username"] ==null)
            {
                filterContext.Result = new RedirectResult("~/Home/Loginpage?session=SessionTimeout");
                
            }
            base.OnActionExecuting(filterContext);

        }
    }
}
