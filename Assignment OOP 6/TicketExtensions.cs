using System;
using System.Collections.Generic;
using System.Linq;

namespace AssignmentOOP6
{
    public static class TicketExtensions
    {
        public static string ToReceipt(this Ticket t)
        {
            if (t == null) throw new ArgumentNullException(nameof(t));
            var status = t.Booked ? "Booked" : "Not Booked";
            return $"========== RECEIPT ==========\n  Movie    : {t.Movie}\n  Type     : {t.GetType().Name}\n  Price    : {t.Price}\n  Final    : {t.FinalPrice():F2}\n  Status   : {status}\n=============================\n";
        }

        public static double TotalRevenue(this IEnumerable<Ticket> tickets)
        {
            if (tickets == null) throw new ArgumentNullException(nameof(tickets));
            return Math.Round(tickets.Where(t => t.Booked).Sum(t => t.FinalPrice()), 2);
        }
    }
}
