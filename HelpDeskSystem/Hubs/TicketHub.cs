using Microsoft.AspNetCore.SignalR;

namespace HelpDeskSystem.Hubs
{
    public class TicketHub : Hub
    {
        public async Task JoinTicketGroup(int ticketId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Ticket_{ticketId}");
        }

        public async Task JoinNotificationGroup()
        {
            if (Context.User?.Identity?.IsAuthenticated == true)
            {
                // Join general notification group
                await Groups.AddToGroupAsync(Context.ConnectionId, "AllUsers");

                // Join role-specific groups
                if (Context.User.IsInRole("Admin")) await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
                if (Context.User.IsInRole("SupportAgent")) await Groups.AddToGroupAsync(Context.ConnectionId, "Agents");
                
                // Join personal group for direct notifications
                var userId = Context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId != null) await Groups.AddToGroupAsync(Context.ConnectionId, $"User_{userId}");
            }
        }

        public async Task LeaveTicketGroup(int ticketId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Ticket_{ticketId}");
        }
    }
}
