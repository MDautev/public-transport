namespace PublicTransport.Models
{
    public class Passenger : User
    {
        public decimal Balance { get; set; }
        public string CardNumber { get; set; }

        public Passenger()
        {
            Role = UserRole.Passenger;
        }
    }
}