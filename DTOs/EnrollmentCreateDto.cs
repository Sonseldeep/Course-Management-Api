namespace University.Api.DTOs;

/// <summary>
/// Data Transfer Object for creating a new enrollment.
/// </summary>
public class EnrollmentCreateDto
{
    /// <summary>
    /// The date the student is enrolled in the course.
    /// </summary>
    public DateTime EnrolledOn { get; set; }
    /// <summary>
    /// The unique identifier of the student.
    /// </summary>
    public int StudentId { get; set; }
    /// <summary>
    /// The unique identifier of the course.
    /// </summary>
    public int CourseId { get; set; }
}
