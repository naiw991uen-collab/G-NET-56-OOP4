namespace Assignment_OOP_4.cinema
{
    public class IMAXTicket : Ticket
    {
        public bool Is3D { get;  set; }

        public IMAXTicket(string movieName, decimal price, bool is3D) : base(movieName, price)
        {
            Is3D = is3D;
            if (Is3D)
            {
                this.Price += 30m;
            }
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            string Imax3DStatus = Is3D ? "Yes" : "No";
            Console.WriteLine($" | IMAX 3D: {Imax3DStatus}");
        }
    }
}
