using HelpDeskSystem.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskSystem.Models.ViewModels
{
    public class UserManagementViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CurrentRole { get; set; } = string.Empty;
        public IEnumerable<string> AllRoles { get; set; } = new List<string>();
    }
}
