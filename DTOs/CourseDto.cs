namespace University.Api.DTOs;

public class CourseDto
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public int Credits { get; set; }

}