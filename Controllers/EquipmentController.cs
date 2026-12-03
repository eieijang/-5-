using EquipmentLoan.Models;
using EquipmentLoan.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentLoan.Controllers;

public class EquipmentController : Controller
{
    private static readonly List<Equipment> _items = new()
    {
        new() { Id = 1, Name = "โน้ตบุ๊ก Dell Latitude", CategoryName = "คอมพิวเตอร์" },
        new() { Id = 2, Name = "โปรเจกเตอร์ Epson", CategoryName = "โสตทัศน์", IsAvailable = false },
        new() { Id = 3, Name = "Arduino Uno", CategoryName = "ไมโครคอนโทรลเลอร์" },
        new() { Id = 4, Name = "จอมอนิเตอร์ LG", CategoryName = "คอมพิวเตอร์" },
    };

    // GET /Equipment หรือ /Equipment/Index
    public IActionResult Index()
    {
        ViewData["Title"] = "รายการอุปกรณ์";
        var vm = new EquipmentListViewModel { Items = _items };
        return View(vm);
    }

    // GET /equipment/5
    [Route("equipment/{id:int}")]
    public IActionResult Details(int id)
    {
        var item = _items.FirstOrDefault(e => e.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    // GET /Equipment/Cards
    public IActionResult Cards()
    {
        ViewData["Title"] = "อุปกรณ์ (แบบการ์ด)";
        return View(new EquipmentListViewModel { Items = _items });
    }

    // GET /Equipment/Search?keyword=arduino
    public IActionResult Search(string? keyword)
    {
        return Json(new { keyword, resultCount = 0 });
    }

    // GET /Equipment/GoHome
    public IActionResult GoHome()
    {
        return RedirectToAction("Index", "Home");
    }
}
