namespace University.Api.DTOs;

/// <summary>
/// Data Transfer Object for returning enrollment information.
/// </summary>
public class EnrollmentDto
{
    /// <summary>
    /// The unique identifier for the enrollment.
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// The date the student was enrolled in the course.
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