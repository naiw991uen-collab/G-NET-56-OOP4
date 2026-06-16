namespace Assignment_OOP_4.cinema
{
    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; } = 50m;

        public VIPTicket(string movieName, decimal price, bool loungeAccess) : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            string longStatus = LoungeAccess ? "Yes" : "No";
            Console.WriteLine($" | Longe: {longStatus} | ServiceFee: {ServiceFee}");
        }
    }
}
