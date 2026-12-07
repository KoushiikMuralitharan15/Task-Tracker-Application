namespace TaskTracker.Domain.Entities;

public class TaskItem
{
    public int TaskId { get; set; }
    public int UserId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public decimal Eta { get; set; }
    public DateOnly TaskDate { get; set; }
    public string AssignedTo { get; set; } = string.Empty;
    public string AssignedBy { get; set; } = string.Empty;
    public string SupportType { get; set; } = string.Empty;
    public string PriorityType { get; set; } = string.Empty;
    public string DescriptionField { get; set; } = string.Empty;
}
