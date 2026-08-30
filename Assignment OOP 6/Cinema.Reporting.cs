using System;

namespace AssignmentOOP6
{
    public partial class Cinema
    {
        public void PrintAllTickets()
        {
            Console.WriteLine(" --- All Tickets (from Cinema.Reporting) ---");
            foreach (var t in _tickets)
            {
                Console.WriteLine(" " + t.ToString());
            }
            Console.WriteLine();
        }

        public void PrintStatistics()
        {
            Console.WriteLine(" --- Polymorphism: Final Price per Ticket ---");
            foreach (var t in _tickets)
            {
                Console.WriteLine($" {t.GetType().Name} => Final Price: {t.FinalPrice():F2}");
            }
            Console.WriteLine();
        }
    }
}
