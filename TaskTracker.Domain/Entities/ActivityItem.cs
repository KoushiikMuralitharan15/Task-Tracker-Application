namespace TaskTracker.Domain.Entities;

public class ActivityItem
{
    public int ActivityId { get; set; }
    public int TaskId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string DescriptionField { get; set; } = string.Empty;
    public decimal ActivityHours { get; set; }
}
