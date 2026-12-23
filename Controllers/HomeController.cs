using Microsoft.AspNetCore.Mvc;
using PortfolioApp.Models;
using PortfolioApp.Services;

namespace PortfolioApp.Controllers
{
    public class HomeController(PortfolioDataService portfolioService) : Controller
    {
        public IActionResult Index()
        {
            var model = portfolioService.GetPortfolioData();
            return View(model);
        }
    }
}
