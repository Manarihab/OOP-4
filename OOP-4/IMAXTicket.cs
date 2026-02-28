using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3
{
    internal class IMAXTicket : Ticket
    {
        public bool Is3D;
        public IMAXTicket(string movieName, decimal price, bool is3D) : base(movieName, price)
        {
            Is3D = is3D;
            Price = is3D ? price + 30 : price;
        }
        
        public override void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} | IMAX 3D: {(Is3D ? "Yes" : "No")} ");
        }
    }
}
