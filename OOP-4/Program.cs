using OOP_3;

namespace OOP_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1

            //Q1
            //Static Binding happens at compile time , where the method to be called is determined based on the reference type
            //while Dynamic Binding happens at runtime, where the method to be called is determined based on the object type.

            //Q2
            //method overloading is static polymorphism, where multiple methods have the same name but different parameters in the same class, 
            //while method overriding is dynamic polymorphism, where a subclass provides a different implementation of a method that is already defined in its superclass.

            //Q3
            //virtual and override, virtual is used in the base class to indicate that a method can be overridden, while override is used in the derived class to provide a new implementation of the virtual method defined in the base class.

            #endregion

            #region Part 2
            
            Cinema cinema = new Cinema("Route");
            cinema.OpenCinema();
            StandardTicket t1 = new StandardTicket("Movie 1", 100, "A-1");
            VIPTicket t2 = new VIPTicket("Movie 2", 200, true);
            IMAXTicket t3 = new IMAXTicket("Movie 3", 300, true);
            Console.WriteLine("====== Set Price test ======");
            t1.setPrice(150);
            Console.WriteLine($"Setting price directly: {t1.Price}");
            t1.setPrice(100m,1.5m);
            Console.WriteLine($"Setting price with multiplier: 100 x 1.5 = {t1.Price}");
            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);
            cinema.PrintAllTickets();
            Console.WriteLine("====== Process single ticket ======");
            ProcessTicket(t2);
            cinema.CloseCinema();
            #endregion
        }
        static void ProcessTicket(Ticket t)
        {
            t.PrintTicket();
        }
    }
}
