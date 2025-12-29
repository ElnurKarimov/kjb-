using Microsoft.AspNetCore.Mvc;
using Shoppers.Data;
using Shoppers.HomeViewModel;
using Shoppers.Models;

namespace Shoppers.Controllers
{
    public class HomeController : Controller
    {
        private ShoppersDbContext _context;
        public HomeController(ShoppersDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Products>products = _context.products.ToList();
            Summery summery=_context.summery.FirstOrDefault();
            HomeVM homeVM = new HomeVM{
                products= products,
                summery= summery
            };

            return View(homeVM);
        }
    }
}
