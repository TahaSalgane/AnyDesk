using HelpDeskSystem.Data.Entities;

namespace HelpDeskSystem.Repositories.Interfaces
{
    public interface ITicketRepository
    {
        Task<IEnumerable<Ticket>> GetAllTicketsAsync();
        Task<IEnumerable<Ticket>> GetTicketsByClientIdAsync(string clientId);
        Task<IEnumerable<Ticket>> GetTicketsByAgentIdAsync(string agentId);
        Task<Ticket?> GetTicketByIdAsync(int id);
        Task AddTicketAsync(Ticket ticket);
        Task UpdateTicketAsync(Ticket ticket);
        Task DeleteTicketAsync(int id);
        Task<IEnumerable<Category>> GetCategoriesAsync();
        
        // Notification Methods
        Task AddNotificationAsync(Notification notification);
        Task<IEnumerable<Notification>> GetNotificationsByUserIdAsync(string userId, int count);
        Task<Notification?> GetNotificationByIdAsync(int id);
        Task UpdateNotificationAsync(Notification notification);
        Task MarkAllAsReadAsync(string userId);
    }
}
