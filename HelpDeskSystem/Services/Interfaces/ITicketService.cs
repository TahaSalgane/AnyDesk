using HelpDeskSystem.Data.Entities;

namespace HelpDeskSystem.Services.Interfaces
{
    public interface ITicketService
    {
        Task<IEnumerable<Ticket>> GetAllTicketsAsync();
        Task<IEnumerable<Ticket>> GetClientTicketsAsync(string clientId);
        Task<IEnumerable<Ticket>> GetAgentTicketsAsync(string agentId);
        Task<Ticket?> GetTicketDetailsAsync(int id);
        Task CreateTicketAsync(Ticket ticket);
        Task UpdateTicketStatusAsync(int ticketId, HelpDeskSystem.Models.Enums.TicketStatus status);
        Task AssignTicketAsync(int ticketId, string agentId);
        Task AddMessageAsync(int ticketId, string senderId, string messageBody);
        Task<IEnumerable<Category>> GetCategoriesAsync();
        
        // Notifications
        Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId, int count = 10);
        Task MarkNotificationAsReadAsync(int notificationId);
        Task MarkAllNotificationsAsReadAsync(string userId);
    }
}
