using RetailOrderingSystem.Web.Models;

namespace RetailOrderingSystem.Web.Services
{
    public class AuthStateService
    {
        public User? CurrentUser { get; private set; }
        public bool IsLoggedIn => CurrentUser != null;
        public string UserName => CurrentUser?.Name ?? "";
        public string UserRole => CurrentUser?.Role ?? "Customer";

        public event Action? OnAuthenticationChanged;

        public void Login(string email)
        {
            // In a real app, this would validate against a database
            // For demo purposes, any email works
            CurrentUser = new User
            {
                Id = 1,
                Name = email.Split('@')[0],
                Email = email,
                Role = email.Contains("admin") ? "Admin" : "Customer"
            };
            
            OnAuthenticationChanged?.Invoke();
        }

        public void Logout()
        {
            CurrentUser = null;
            OnAuthenticationChanged?.Invoke();
        }

        public bool IsAdmin => CurrentUser?.Role == "Admin";
    }
}
