using Microsoft.AspNetCore.Mvc;
using Abp.AspNetCore.Mvc.Authorization;
using My-Project.Controllers;

namespace My-Project.Web.Controllers
{
    [AbpMvcAuthorize]
    public class HomeController : My-ProjectControllerBase
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}
