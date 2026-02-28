using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3
{
    internal class StandardTicket : Ticket
    {
        public string Seat;
        public StandardTicket(string movieName, decimal price,string seat):base(movieName, price)
        {
            Seat = seat;
        }
        
        public override void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} | Seat: {Seat}");
        }
    }
}
