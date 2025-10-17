using Microsoft.AspNetCore.Mvc;
using RoyalFamilyTree.Services;

namespace RoyalFamilyTree.Controllers
{
    public class HomeController : Controller
    {
        private readonly FamilyTreeService _tree;

        public HomeController(FamilyTreeService tree)
        {
            _tree = tree;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }
    }
}
