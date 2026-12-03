using Microsoft.AspNetCore.Mvc;

namespace EquipmentLoan.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Privacy() => View();

    public IActionResult Error() => Content("เกิดข้อผิดพลาด");
}
