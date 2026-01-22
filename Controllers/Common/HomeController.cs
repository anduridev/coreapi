using Microsoft.AspNetCore.Mvc;

namespace NeoBankContainers.Services.Core.API.Controllers.Common
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return Ok("Welcome to ExchangaPay");

        }
    }
}
