namespace AutomationPortalApi.Entities;

public class ToolAccess
{
    public int Id { get; set; }

    public int ToolId { get; set; }
    public AutomationTool? Tool { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
}
