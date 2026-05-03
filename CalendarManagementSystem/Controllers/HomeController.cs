using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using CalendarManagementSystem.Models;
using CalendarManagementSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace CalendarManagementSystem.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Lấy danh sách cuộc hẹn để hiển thị lên lịch ở trang chủ
        var appointments = await _context.Appointments
            .OrderBy(a => a.StartTime)
            .ToListAsync();

        return View(appointments);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    //public IActionResult Error()
    //{
    //    return View(new ErrorViewModel { RequestId = Activity.CurrentTag?.Id ?? HttpContext.TraceIdentifier });
    //}
}