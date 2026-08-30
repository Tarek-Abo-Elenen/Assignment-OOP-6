using System;
using System.Collections.Generic;

namespace AssignmentOOP6
{
    public partial class Cinema
    {
        private readonly List<Ticket> _tickets = new();
        private bool _projectorOn = false;

        public void AddTicket(Ticket t)
        {
            if (t == null) throw new ArgumentNullException(nameof(t));
            _tickets.Add(t);
        }

        public IReadOnlyList<Ticket> Tickets => _tickets.AsReadOnly();

        public void BookAll()
        {
            foreach (var t in _tickets)
                t.Book();
        }

        public void Open()
        {
            Console.WriteLine("=== Cinema Opened ===");
            ProjectorOn();
            Console.WriteLine();
        }

        public void Close()
        {
            ProjectorOff();
            Console.WriteLine("=== Cinema Closed ===");
        }

        private void ProjectorOn()
        {
            _projectorOn = true;
            Console.WriteLine(" Projector ON");
        }

        private void ProjectorOff()
        {
            _projectorOn = false;
            Console.WriteLine();
            Console.WriteLine(" Projector OFF");
        }
    }
}
