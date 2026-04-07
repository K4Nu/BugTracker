namespace BugTracker.Models;

public enum BugStatus { Open, InProgress, Resolved, Closed }
public enum BugPriority { Low, Medium, High, Critical }

public class Bug
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public BugStatus Status { get; set; } = BugStatus.Open;
    public BugPriority Priority { get; set; } = BugPriority.Medium;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public int? ReportedById { get; set; }
    public User? ReportedBy { get; set; }

    public int? AssignedToId { get; set; }
    public User? AssignedTo { get; set; }
}