namespace Assignment_OOP_4.cinema
{
    public class Ticket
    {
        public string MovieName { get; set; }
        public int TicketId { get; private set; }
        private decimal price;
        private static int TotalCount = 0;

        public decimal Price
        {
            get
            {
                return price;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Price must be greater than 0");
                }
                price = value;
            }

        }

        public decimal PriceAfterTax
        {
            get
            {
                return price * 1.14m;
            }
        }

        public Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;
            TotalCount++;
            TicketId = TotalCount;
        }

        public static int GetTotalTickets()
        {
            return TotalCount;
        }

        public void SetPrice(decimal NewPrice)
        {
            Price = NewPrice;
        }

        public void SetPrice(decimal BasePrice , decimal MultiblePrice)
        {
            Price = BasePrice  * MultiblePrice;
        }

        public virtual void PrintTicket()
        {
            Console.Write($"Ticket #{TicketId} | {MovieName} | Price: {price:G29} EGP | After Tax: {PriceAfterTax:F2} EGP");
        }

    }
}
