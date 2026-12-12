using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PlasticBagsFactory.Models;

namespace PlasticBagsFactory.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Manager") || User.IsInRole("Accountant") || User.IsInRole("Supervisor"))
                return RedirectToAction("Index", "Products");
            if (User.IsInRole("Worker"))
                return RedirectToAction("MyTasks", "Production");
            if (User.IsInRole("Supplier"))
                return RedirectToAction("Index", "SupplierPortal");
            return RedirectToAction("Index", "Shop");
        }

        return RedirectToAction("Index", "Shop");
    }

    [HttpPost]
    public IActionResult SetLanguage(string culture, string returnUrl = "/")
    {
        Response.Cookies.Append(
            Microsoft.AspNetCore.Localization.CookieRequestCultureProvider.DefaultCookieName,
            Microsoft.AspNetCore.Localization.CookieRequestCultureProvider.MakeCookieValue(
                new Microsoft.AspNetCore.Localization.RequestCulture(culture)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) });

        return LocalRedirect(string.IsNullOrEmpty(returnUrl) ? "/" : returnUrl);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
