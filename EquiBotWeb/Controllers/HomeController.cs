using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EquiBotWeb.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        /// <summary>
        /// WebHost
        /// </summary>
        private IWebHostEnvironment _IWebHost { get; }

        /// <summary>
        /// Home
        /// </summary>
        public HomeController(IWebHostEnvironment iWebHost)
        {
            this._IWebHost = iWebHost;
        }

        /// <summary>
        /// Index
        /// </summary>
        public IActionResult Index()
        {
            var rootPath = _IWebHost.WebRootPath;
            var rootIndex = $"{rootPath}/index.html";
            if (!System.IO.File.Exists(rootIndex))
            {
                return View("No File");
            }
            var fileResult = PhysicalFile(rootIndex, "text/html; charset=UTF-8");
            return fileResult;
        }
    }
}

