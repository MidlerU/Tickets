using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TicketsApp
{
    public enum TicketCategory
    {
        Standard,
        VIP,
        Premium,
        Platinum,
        Student,
        Child,
        Concession
    }

    public class Ticket
    {
        public string EventName { get; set; }
        public decimal Price { get; set; }
        public int AvailableTickets { get; set; }
        public TicketCategory Category { get; set; }

        public Ticket(string eventName, decimal price, int availableTickets, TicketCategory category)
        {
            EventName = eventName;
            Price = price;
            AvailableTickets = availableTickets;
            Category = category;
        }
        public void Upgrade()
        {
            AvailableTickets += 1;

            if (Category == TicketCategory.Standard) Category = TicketCategory.VIP;
            else if (Category == TicketCategory.VIP) Category = TicketCategory.Premium;
            else if (Category == TicketCategory.Premium) Category = TicketCategory.Platinum;
        }
    }

    public class BoxOffice
    {
        public string Name { get; set; }
        public List<Ticket> Tickets { get; set; } = new List<Ticket>();

        public BoxOffice(String name)
        {
            Name = name;
            Tickets = new List<Ticket>();
        }
        public void AddtTicket(Ticket ticket)
        {
            Tickets.Add(ticket);
        }
    }

    public partial class FormTickets : Form
    {

        public FormTickets()
        {
            InitializeComponent();
        }
    }
}
