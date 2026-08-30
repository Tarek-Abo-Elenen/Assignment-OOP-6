using System;

namespace AssignmentOOP6
{
    public class StandardTicket : Ticket
    {
        public string Seat { get; set; }

        public StandardTicket(int id, string movie, double price, string seat)
            : base(id, movie, price)
        {
            Seat = seat;
        }

        public override double FinalPrice()
        {
            return Math.Round(Price * 1.14, 2);
        }

        public override string ToString()
        {
            return $"[Ticket #{Id}] {Movie} | Standard | Seat: {Seat} | Price: {Price} | Final: {FinalPrice():F2} | Booked: {(Booked ? "Yes" : "No")}";
        }
    }
}
