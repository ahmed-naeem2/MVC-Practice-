using Microsoft.AspNetCore.Mvc;

namespace LayoutViewsExample.Controllers
{
	public class ProductController : Controller
	{
		[Route("product")]
		public IActionResult Index()
		{
			return View();
		}
		[Route("search-product")]
		public IActionResult Search()
		{
			return View();
		}
		[Route("prder-product")]
		public IActionResult Order()
		{
			return View();
		}
	}
}
