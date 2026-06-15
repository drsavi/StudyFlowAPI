namespace StudyFlow.Api.Entities;

public class Course
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
