using System;

namespace AssignmentOOP6
{
    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public double Fee { get; set; }

        public VIPTicket(int id, string movie, double price, bool loungeAccess, double fee)
            : base(id, movie, price)
        {
            LoungeAccess = loungeAccess;
            Fee = fee;
        }

        public override double FinalPrice()
        {
            return Math.Round((Price + Fee) * 1.14, 2);
        }

        public override string ToString()
        {
            return $"[Ticket #{Id}] {Movie} | VIP | Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {Fee} | Price: {Price} | Final: {FinalPrice():F2} | Booked: {(Booked ? "Yes" : "No")}";
        }
    }
}
