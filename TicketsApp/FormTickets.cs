using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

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

        public BoxOffice(string name)
        {
            Name = name;
            Tickets = new List<Ticket>();
        }

        public void AddTicket(Ticket ticket)
        {
            Tickets.Add(ticket);
        }
    }

    // --- ЗАДАНИЯ 3 и 4 (хранение в обычном .txt) ---
    public static class DataStorage
    {
        private static readonly string FilePath = "box_offices.txt";

        public static List<BoxOffice> GetInitialData()
        {
            var central = new BoxOffice("Центральная касса");
            central.AddTicket(new Ticket("Концерт \"Группа\"", 2500, 50, TicketCategory.Standard));
            central.AddTicket(new Ticket("Балет \"Лебединое озеро\"", 3500, 30, TicketCategory.VIP));

            var north = new BoxOffice("Северная касса");
            north.AddTicket(new Ticket("Выставка роботов", 800, 120, TicketCategory.Child));
            north.AddTicket(new Ticket("Театр драмы", 1500, 40, TicketCategory.Student));

            return new List<BoxOffice> { central, north };
        }

        public static void SaveData(List<BoxOffice> boxOffices)
        {
            var lines = new List<string>();
            foreach (var office in boxOffices)
            {
                lines.Add($"OFFICE;{office.Name}");
                foreach (var t in office.Tickets)
                {
                    lines.Add($"TICKET;{t.EventName};{t.Price};{t.AvailableTickets};{t.Category}");
                }
            }
            File.WriteAllLines(FilePath, lines);
        }

        public static List<BoxOffice> LoadData()
        {
            if (!File.Exists(FilePath))
            {
                var initial = GetInitialData();
                SaveData(initial);
                return initial;
            }

            var result = new List<BoxOffice>();
            BoxOffice currentOffice = null;

            foreach (var line in File.ReadAllLines(FilePath))
            {
                var parts = line.Split(';');
                if (parts[0] == "OFFICE")
                {
                    currentOffice = new BoxOffice(parts[1]);
                    result.Add(currentOffice);
                }
                else if (parts[0] == "TICKET" && currentOffice != null)
                {
                    string name = parts[1];
                    decimal price = decimal.Parse(parts[2]);
                    int count = int.Parse(parts[3]);
                    TicketCategory cat = (TicketCategory)Enum.Parse(typeof(TicketCategory), parts[4]);

                    currentOffice.AddTicket(new Ticket(name, price, count, cat));
                }
            }
            return result;
        }
    }

    public partial class FormTickets : Form
    {
        public FormTickets()
        {
            InitializeComponent();
            DataStorage.LoadData();
        }
    }
}
