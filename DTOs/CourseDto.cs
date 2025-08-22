namespace University.Api.DTOs;

/// <summary>
/// Data Transfer Object for returning course information.
/// </summary>
public class CourseDto
{
    /// <summary>
    /// The unique identifier for the course.
    /// </summary>
    public int Id { get; set; }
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