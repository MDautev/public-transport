namespace PublicTransport.Model
{
    public class Controller : User
    {
        public string BadgeNumber { get; set; }
        public Controller()
        {
            Role = UserRole.Controller;
        }
    }
}