namespace University.Api.DTOs;

/// <summary>
/// Data Transfer Object for creating a new student.
/// </summary>
public class StudentCreateDto
{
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
