namespace University.Api.DTOs;

/// <summary>
/// Data Transfer Object for creating a new course.
/// </summary>
public class CourseCreateDto
{
    /// <summary>
    /// The title of the course.
    /// </summary>
    public required string Title { get; set; }
    /// <summary>
    /// The description of the course.
    /// </summary>
    public required string Description { get; set; }
    /// <summary>
    /// The number of credits for the course.
    /// </summary>
    public int Credits { get; set; }
}
