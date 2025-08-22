namespace University.Api.DTOs;

/// <summary>
/// Data Transfer Object for returning student information.
/// </summary>
public class StudentDto
{
    /// <summary>
    /// The unique identifier for the student.
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// The first name of the student.
    /// </summary>
    public required string FirstName { get; set; }
    /// <summary>
    /// The last name of the student.
    /// </summary>
    public required string LastName { get; set; }
    /// <summary>
    /// The date of birth of the student.
    /// </summary>
    public DateTime DateOfBirth { get; set; }
}