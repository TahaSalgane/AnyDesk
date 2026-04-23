using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HelpDeskSystem.Models;
using HelpDeskSystem.Services.Interfaces;
using HelpDeskSystem.Models.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace HelpDeskSystem.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ITicketService _ticketService;

    public HomeController(ILogger<HomeController> logger, ITicketService ticketService)
    {
        _logger = logger;
        _ticketService = ticketService;
    }

    public async Task<IActionResult> Index()
    {
        if (!User.Identity?.IsAuthenticated ?? false)
        {
            return View();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var role = User.IsInRole("Admin") ? "Admin" : User.IsInRole("SupportAgent") ? "SupportAgent" : "Client";
        
        IEnumerable<Data.Entities.Ticket> tickets;
        if (role == "Admin")
        {
            tickets = await _ticketService.GetAllTicketsAsync();
        }
        else if (role == "SupportAgent")
        {
            var all = await _ticketService.GetAllTicketsAsync();
            tickets = all.Where(t => t.AgentId == null || t.AgentId == userId);
        }
        else
        {
            tickets = await _ticketService.GetClientTicketsAsync(userId!);
        }

        var viewModel = new HomeDashboardViewModel
        {
            UserRole = role,
            TotalTickets = tickets.Count(),
            NewTickets = tickets.Count(t => t.Status == Models.Enums.TicketStatus.New),
            OpenTickets = tickets.Count(t => t.Status == Models.Enums.TicketStatus.Open),
            ResolvedTickets = tickets.Count(t => t.Status == Models.Enums.TicketStatus.Resolved),
            RecentTickets = tickets.Take(10)
        };

        return View("Dashboard", viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
