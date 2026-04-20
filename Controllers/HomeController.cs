using Microsoft.AspNetCore.Mvc;

namespace NorthwindLinqDemo.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Error() => View();
}
