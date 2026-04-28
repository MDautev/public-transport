using PublicTransport.Models;
using PublicTransport.Services;

namespace PublicTransport
{
    public static class AppSession
    {
        
        public static AuthService Auth { get; } = new AuthService();

        public static User CurrentUser { get; set; }

        public static void SeedTestUsers()
        {
            Auth.Register("admin", "admin123", UserRole.Admin);

            Auth.Register("guest", "guest123", UserRole.Passenger);
        }
    }
}
