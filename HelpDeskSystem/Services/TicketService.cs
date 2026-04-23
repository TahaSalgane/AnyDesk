using HelpDeskSystem.Data.Entities;
using HelpDeskSystem.Models.Enums;
using HelpDeskSystem.Repositories.Interfaces;
using HelpDeskSystem.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;
using HelpDeskSystem.Hubs;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskSystem.Services
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly IHubContext<TicketHub> _hubContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public TicketService(
            ITicketRepository ticketRepository, 
            IHubContext<TicketHub> hubContext, 
            UserManager<ApplicationUser> userManager)
        {
            _ticketRepository = ticketRepository;
            _hubContext = hubContext;
            _userManager = userManager;
        }

        public async Task<IEnumerable<Ticket>> GetAllTicketsAsync()
        {
            return await _ticketRepository.GetAllTicketsAsync();
        }

        public async Task<IEnumerable<Ticket>> GetClientTicketsAsync(string clientId)
        {
            return await _ticketRepository.GetTicketsByClientIdAsync(clientId);
        }

        public async Task<IEnumerable<Ticket>> GetAgentTicketsAsync(string agentId)
        {
            return await _ticketRepository.GetTicketsByAgentIdAsync(agentId);
        }

        public async Task<Ticket?> GetTicketDetailsAsync(int id)
        {
            return await _ticketRepository.GetTicketByIdAsync(id);
        }

        public async Task CreateTicketAsync(Ticket ticket)
        {
            ticket.CreatedAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;
            ticket.Status = TicketStatus.New;
            await _ticketRepository.AddTicketAsync(ticket);

            await NotifyRoleAsync("Admin", "New Ticket Created", $"Ticket #{ticket.Id}: {ticket.Title}", $"/Tickets/Details/{ticket.Id}");
            await NotifyRoleAsync("SupportAgent", "New Ticket Created", $"Ticket #{ticket.Id}: {ticket.Title}", $"/Tickets/Details/{ticket.Id}");
        }

        public async Task UpdateTicketStatusAsync(int ticketId, TicketStatus status)
        {
            var ticket = await _ticketRepository.GetTicketByIdAsync(ticketId);
            if (ticket != null)
            {
                var clientId = ticket.ClientId;
                var agentId = ticket.AgentId;
                var ticketTitle = ticket.Title;

                ticket.Status = status;
                ticket.UpdatedAt = DateTime.UtcNow;
                await _ticketRepository.UpdateTicketAsync(ticket);

                // Notify Client (Explicitly using the stored clientId)
                await NotifyUserAsync(clientId, "Ticket Status Updated", $"Ticket #{ticket.Id} ({ticketTitle}) is now {status}", $"/Tickets/Details/{ticket.Id}");

                // Notify Agent if assigned
                if (!string.IsNullOrEmpty(agentId))
                {
                    await NotifyUserAsync(agentId, "Ticket Status Updated", $"Assigned ticket #{ticket.Id} changed to {status}", $"/Tickets/Details/{ticket.Id}");
                }

                // Notify Admins
                await NotifyRoleAsync("Admin", "Ticket Status Updated", $"Ticket #{ticket.Id} updated by {status}", $"/Tickets/Details/{ticket.Id}");
            }
        }

        public async Task AssignTicketAsync(int ticketId, string agentId)
        {
            var ticket = await _ticketRepository.GetTicketByIdAsync(ticketId);
            if (ticket != null)
            {
                ticket.AgentId = agentId;
                ticket.Status = TicketStatus.Open;
                ticket.UpdatedAt = DateTime.UtcNow;
                await _ticketRepository.UpdateTicketAsync(ticket);

                await NotifyUserAsync(ticket.ClientId, "Agent Assigned", $"An agent has been assigned to your ticket #{ticket.Id}", $"/Tickets/Details/{ticket.Id}");
                await NotifyRoleAsync("Admin", "Ticket Assigned", $"Ticket #{ticket.Id} assigned to agent.", $"/Tickets/Details/{ticket.Id}");
            }
        }

        public async Task AddMessageAsync(int ticketId, string senderId, string messageBody)
        {
            var ticket = await _ticketRepository.GetTicketByIdAsync(ticketId);
            if (ticket != null)
            {
                var message = new TicketMessage
                {
                    TicketId = ticketId,
                    SenderId = senderId,
                    MessageBody = messageBody,
                    SentAt = DateTime.UtcNow
                };
                
                ticket.Messages.Add(message);
                ticket.UpdatedAt = DateTime.UtcNow;
                await _ticketRepository.UpdateTicketAsync(ticket);

                var senderName = ticket.Messages.LastOrDefault(m => m.SenderId == senderId)?.Sender?.FullName ?? "User";

                await _hubContext.Clients.Group($"Ticket_{ticketId}")
                    .SendAsync("ReceiveMessage", senderId, senderName, messageBody, message.SentAt.ToString("T"));

                string targetUserId = (senderId == ticket.ClientId) ? ticket.AgentId! : ticket.ClientId;
                if (!string.IsNullOrEmpty(targetUserId))
                {
                    await NotifyUserAsync(targetUserId, "New Message", $"New message on ticket #{ticket.Id} from {senderName}", $"/Tickets/Details/{ticket.Id}");
                }

                await NotifyRoleAsync("Admin", "New Message Activity", $"Activity on Ticket #{ticket.Id}: {senderName} sent a message.", $"/Tickets/Details/{ticket.Id}");
            }
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            return await _ticketRepository.GetCategoriesAsync();
        }

        public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId, int count = 10)
        {
            return await _ticketRepository.GetNotificationsByUserIdAsync(userId, count);
        }

        public async Task MarkAllNotificationsAsReadAsync(string userId)
        {
            await _ticketRepository.MarkAllAsReadAsync(userId);
        }

        public async Task MarkNotificationAsReadAsync(int notificationId)
        {
            var notification = await _ticketRepository.GetNotificationByIdAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                await _ticketRepository.UpdateNotificationAsync(notification);
            }
        }

        private async Task NotifyUserAsync(string userId, string title, string message, string url)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Url = url,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };
            await _ticketRepository.AddNotificationAsync(notification);

            await _hubContext.Clients.Group($"User_{userId}").SendAsync("ReceiveNotification", title, message, url);
        }

        private async Task NotifyRoleAsync(string roleName, string title, string message, string url)
        {
            var usersInRole = await _userManager.GetUsersInRoleAsync(roleName);
            foreach (var user in usersInRole)
            {
                await NotifyUserAsync(user.Id, title, message, url);
            }
        }
    }
}
