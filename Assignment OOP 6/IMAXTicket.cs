using System;

namespace AssignmentOOP6
{
    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(int id, string movie, double price, bool is3D)
            : base(id, movie, price)
        {
            Is3D = is3D;
        }

        public override double FinalPrice()
        {
            return Math.Round(Price * 1.14, 2);
        }

        public override string ToString()
        {
            return $"[Ticket #{Id}] {Movie} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | Price: {Price} | Final: {FinalPrice():F2} | Booked: {(Booked ? "Yes" : "No")}";
        }
    }
}
