using System;
using AssignmentOOP6;

var cinema = new Cinema();
cinema.Open();

var t1 = new StandardTicket(1, "Inception", 80, "A5");
var t2 = new VIPTicket(2, "Avengers", 200, true, 50);
var t3 = new IMAXTicket(3, "Dune", 130, true);

t1.Book();
t2.Book();
t3.Book();

cinema.AddTicket(t1);
cinema.AddTicket(t2);
cinema.AddTicket(t3);

Console.WriteLine();
cinema.PrintAllTickets();

cinema.PrintStatistics();

Console.WriteLine(" --- Extension Method: Receipt ---");
Console.WriteLine(t2.ToReceipt());

Console.WriteLine(" --- Extension Method: Total Revenue ---");
var tickets = new Ticket[] { t1, t2, t3 };
Console.WriteLine($" Total Revenue: {tickets.TotalRevenue():F2}");
Console.WriteLine();

cinema.Close();