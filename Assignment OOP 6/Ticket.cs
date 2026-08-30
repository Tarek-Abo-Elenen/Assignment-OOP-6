using System;

namespace AssignmentOOP6
{
    public abstract class Ticket
    {
        public int Id { get; }
        public string Movie { get; set; }
        public double Price { get; set; }
        public bool Booked { get; private set; }

        protected Ticket(int id, string movie, double price)
        {
            Id = id;
            Movie = movie;
            Price = price;
        }

        public void Book() => Booked = true;
        public void Cancel() => Booked = false;

        public abstract double FinalPrice();

        public virtual string TypeName() => GetType().Name;

        public override string ToString()
        {
            return $"[Ticket #{Id}] {Movie} | {TypeName()} | Price: {Price} | Final: {FinalPrice():F2} | Booked: {(Booked ? "Yes" : "No")}";
        }
    }
}
