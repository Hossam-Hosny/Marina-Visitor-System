namespace VisitorManagementSystem.Models;

public class Visitor
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Purpose { get; set; }
    public DateTime ArrivalTime { get; set; } = DateTime.UtcNow;
    public VisitorStatus Status { get; set; } = VisitorStatus.Waiting;
    public DateTime? CallTime { get; set; }
}
