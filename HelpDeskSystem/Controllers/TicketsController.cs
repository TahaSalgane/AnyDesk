using HelpDeskSystem.Data.Entities;
using HelpDeskSystem.Models.ViewModels;
using HelpDeskSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace HelpDeskSystem.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly ITicketService _ticketService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TicketsController(ITicketService ticketService, UserManager<ApplicationUser> userManager)
        {
            _ticketService = ticketService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            IEnumerable<Ticket> tickets;

            if (User.IsInRole("Admin"))
            {
                tickets = await _ticketService.GetAllTicketsAsync();
            }
            else if (User.IsInRole("SupportAgent"))
            {
                var allTickets = await _ticketService.GetAllTicketsAsync();
                // Agents see unassigned tickets OR tickets assigned to them
                tickets = allTickets.Where(t => t.AgentId == null || t.AgentId == userId);
            }
            else
            {
                tickets = await _ticketService.GetClientTicketsAsync(userId!);
            }

            return View(tickets);
        }

        public async Task<IActionResult> Details(int id)
        {
            var ticket = await _ticketService.GetTicketDetailsAsync(id);
            if (ticket == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Security check: Clients can only see their own tickets
            if (User.IsInRole("Client") && ticket.ClientId != userId)
            {
                return Forbid();
            }

            var viewModel = new TicketDetailsViewModel
            {
                Ticket = ticket,
                CurrentUserId = userId!
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _ticketService.GetCategoriesAsync();
            var viewModel = new CreateTicketViewModel
            {
                Categories = categories
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTicketViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var ticket = new Ticket
                {
                    Title = model.Title,
                    Description = model.Description,
                    CategoryId = model.CategoryId,
                    Priority = model.Priority,
                    ClientId = userId!,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Status = Models.Enums.TicketStatus.New
                };

                await _ticketService.CreateTicketAsync(ticket);
                return RedirectToAction(nameof(Index));
            }

            model.Categories = await _ticketService.GetCategoriesAsync();
            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,SupportAgent")]
        public async Task<IActionResult> AssignToMe(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _ticketService.AssignTicketAsync(id, userId!);
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [Authorize(Roles = "Admin,SupportAgent")]
        public async Task<IActionResult> UpdateStatus(int id, HelpDeskSystem.Models.Enums.TicketStatus status)
        {
            await _ticketService.UpdateTicketStatusAsync(id, status);
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> AddMessage(int ticketId, string messageBody)
        {
            if (!string.IsNullOrWhiteSpace(messageBody))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                await _ticketService.AddMessageAsync(ticketId, userId!, messageBody);
            }
            
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Ok();
            }
            
            return RedirectToAction(nameof(Details), new { id = ticketId });
        }
    }
}
