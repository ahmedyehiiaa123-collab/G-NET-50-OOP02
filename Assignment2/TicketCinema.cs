using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    public enum TicketType
    {
        Standard,
        VIP,
        IMAX
    }

    public struct SeatLocation
    {
        public char Row { get; set; }
        public int Number { get; set; }

        public SeatLocation(char row, int number)
        {
            Row = row;
            Number = number;
        }

        public override string ToString()
        {
            return $"{Row}-{Number}";
        }
    }

    public class Ticket
    {
        private string movieName;
        private double price;
        private static int ticketCounter = 0;

        public int TicketId { get; }

        public string MovieName
        {
            get { return movieName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    movieName = value;
            }
        }

        public TicketType Type { get; set; }

        public SeatLocation Seat { get; set; }

        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public double PriceAfterTax
        {
            get { return Price * 1.14; }
        }

        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            ticketCounter++;
            TicketId = ticketCounter;
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }
    }

    public class Cinema
    {
        private Ticket[] tickets = new Ticket[20];

        public Ticket this[int index]
        {
            get
            {
                if (index >= 0 && index < tickets.Length)
                    return tickets[index];
                return null;
            }
            set
            {
                if (index >= 0 && index < tickets.Length)
                    tickets[index] = value;
            }
        }

        public Ticket this[string movieName]
        {
            get
            {
                foreach (var t in tickets)
                {
                    if (t != null && t.MovieName.Equals(movieName, StringComparison.OrdinalIgnoreCase))
                        return t;
                }
                return null;
            }
        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false;
        }
    }

    public static class BookingHelper
    {
        private static int bookingCounter = 0;

        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double total = numberOfTickets * pricePerTicket;
            if (numberOfTickets >= 5)
                return total * 0.9;
            return total;
        }

        public static string GenerateBookingReference()
        {
            bookingCounter++;
            return $"BK-{bookingCounter}";
        }
    }

    class Program
    {
        static void Main()
        {
            Cinema cinema = new Cinema();

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter data for Ticket {i}:");

                Console.Write("Movie Name: ");
                string movie = Console.ReadLine();

                Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
                TicketType type = (TicketType)int.Parse(Console.ReadLine());

                Console.Write("Seat Row (A-Z): ");
                char row = char.Parse(Console.ReadLine());

                Console.Write("Seat Number: ");
                int number = int.Parse(Console.ReadLine());

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                SeatLocation seat = new SeatLocation(row, number);
                Ticket ticket = new Ticket(movie, type, seat, price);

                cinema.AddTicket(ticket);
                Console.WriteLine();
            }

            Console.WriteLine("===== All Tickets =====");

            for (int i = 0; i < 3; i++)
            {
                var t = cinema[i];
                if (t != null)
                {
                    Console.WriteLine(
                        $"Ticket #{t.TicketId} | {t.MovieName} | {t.Type} | " +
                        $"Seat: {t.Seat} | Price: {t.Price} EGP | " +
                        $"After Tax: {t.PriceAfterTax:F1} EGP");
                }
            }

            Console.WriteLine();
            Console.Write("Enter movie name to search: ");
            string search = Console.ReadLine();

            var found = cinema[search];

            if (found != null)
                Console.WriteLine($"Found: {found.MovieName} | {found.Type} | Seat: {found.Seat}");
            else
                Console.WriteLine("Movie not found.");

            Console.WriteLine();
            Console.WriteLine($"Total Tickets Sold: {Ticket.GetTotalTicketsSold()}");

            Console.WriteLine();
            Console.WriteLine("Booking Reference 1: " + BookingHelper.GenerateBookingReference());
            Console.WriteLine("Booking Reference 2: " + BookingHelper.GenerateBookingReference());

            Console.WriteLine();
            double discounted = BookingHelper.CalcGroupDiscount(5, 80);
            Console.WriteLine($"Group Discount (5 tickets x 80 EGP): {discounted} EGP");

            Console.ReadLine();
        }
    }
}
