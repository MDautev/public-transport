namespace PublicTransport.Model
{
    public class Driver : User
    {
        public string LicenseNumber { get; set; }
        public Driver()
        {
            Role = UserRole.Driver;
        }
    }
}