using System.Globalization;

var appointments = new List<Appointment>();
var running = true;

while (running)
{
    Console.WriteLine();
    Console.WriteLine("=== Appointment Manager ===");
    Console.WriteLine("1. Add Appointment");
    Console.WriteLine("2. View All Appointments");
    Console.WriteLine("3. View Upcoming (Next 7 Days)");
    Console.WriteLine("4. Search Appointments");
    Console.WriteLine("5. Exit");
    Console.Write("Select an option: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            running = AddAppointment();
            break;
        case "2":
            ShowAppointments(appointments.OrderBy(appointment => appointment.Date));
            break;
        case "3":
            var now = DateTime.Now;
            ShowAppointments(appointments
                .Where(appointment => appointment.Date >= now && appointment.Date <= now.AddDays(7))
                .OrderBy(appointment => appointment.Date));
            break;
        case "4":
            running = SearchAppointments();
            break;
        case "5":
        case null:
            running = false;
            break;
        default:
            Console.WriteLine("Invalid option. Enter a number from 1 to 5.");
            break;
    }
}

Console.WriteLine("Goodbye!");

bool AddAppointment()
{
    Console.WriteLine();
    var title = ReadRequiredText("Title: ");
    if (title is null)
    {
        return false;
    }

    var description = ReadRequiredText("Description: ");
    if (description is null)
    {
        return false;
    }

    DateTime date;
    while (true)
    {
        Console.Write("Date and time (MM/dd/yyyy HH:mm): ");
        var dateText = Console.ReadLine();
        if (dateText is null)
        {
            return false;
        }

        if (DateTime.TryParse(dateText, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
        {
            break;
        }

        Console.WriteLine("That date was not recognized. Try a value like 03/28/2026 14:00.");
    }

    appointments.Add(new Appointment(title, description, date));
    Console.WriteLine("Appointment added.");
    return true;
}

string? ReadRequiredText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var text = Console.ReadLine();
        if (text is null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(text))
        {
            return text.Trim();
        }

        Console.WriteLine("Please enter a value.");
    }
}

bool SearchAppointments()
{
    Console.Write("Search title and description: ");
    var keyword = Console.ReadLine();
    if (keyword is null)
    {
        return false;
    }

    if (string.IsNullOrWhiteSpace(keyword))
    {
        Console.WriteLine("Enter a keyword to search.");
        return true;
    }

    var query = keyword.Trim();
    ShowAppointments(appointments
        .Where(appointment =>
            appointment.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            appointment.Description.Contains(query, StringComparison.OrdinalIgnoreCase))
        .OrderBy(appointment => appointment.Date));
    return true;
}

void ShowAppointments(IEnumerable<Appointment> appointmentsToShow)
{
    var results = appointmentsToShow.ToList();
    if (results.Count == 0)
    {
        Console.WriteLine("No appointments found.");
        return;
    }

    Console.WriteLine();
    foreach (var appointment in results)
    {
        Console.WriteLine(appointment.GetDisplayText());
    }
}

public sealed class Appointment
{
    public Appointment(string title, string description, DateTime date)
    {
        Title = title;
        Description = description;
        Date = date;
    }

    public string Title { get; }
    public string Description { get; }
    public DateTime Date { get; }

    public string GetDisplayText() =>
        $"[{Date.ToString("MM/dd/yyyy HH:mm", CultureInfo.InvariantCulture)}] {Title}{Environment.NewLine}{Description}";
}
