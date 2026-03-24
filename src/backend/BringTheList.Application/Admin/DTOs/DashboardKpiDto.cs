namespace BringTheList.Application.Admin.DTOs;

public class DashboardKpiDto
{
    public int ActiveUsers7d { get; set; }
    public int ActiveUsers30d { get; set; }
    public int TasksCreatedToday { get; set; }
    public int TasksCreatedThisWeek { get; set; }
    public int TasksCompletedToday { get; set; }
    public int TasksCompletedThisWeek { get; set; }
    public int BlogPostsPublishedThisMonth { get; set; }
    public int TotalUsers { get; set; }
}
