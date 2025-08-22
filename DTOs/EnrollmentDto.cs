namespace University.Api.DTOs;

public class EnrollmentDto
{
    public int Id { get; set; }
    public DateTime EnrolledOn { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }
}