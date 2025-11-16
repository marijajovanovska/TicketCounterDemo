using TicketCounterDemo.Models;


var tickets = new List<Ticket>
{
    new() { Id = 1, Status = "completed" },
    new() { Id = 2, Status = "open" },
    new() { Id = 3, Status = "completed" },
    new() { Id = 4, Status = "completed" }
};

int completed = countCompletedTickets(tickets);

Console.WriteLine($"Completed tickets: {completed}");

static int countCompletedTickets(List<Ticket> tickets)
{
    if(tickets is null || tickets.Count == 0)
        return 0;

    return tickets.Count(x => !string.IsNullOrWhiteSpace(x.Status) && x.Status.Equals("completed", StringComparison.InvariantCultureIgnoreCase));
}