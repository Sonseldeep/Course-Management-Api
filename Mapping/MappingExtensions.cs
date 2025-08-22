using University.Api.DTOs;
using University.Api.Models;

namespace University.Api.Mapping;

public static class MappingExtensions
{
    public static StudentDto ToDto(this Student student)
    {
        return new StudentDto
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            DateOfBirth = student.DateOfBirth
        };
    }

    public static Student ToEntity(this StudentDto dto)
    {
        return new Student
        {
            Id = dto.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DateOfBirth = dto.DateOfBirth
        };
    }
    
    public static CourseDto ToDto(this Course course)
    {
        return new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            Credits = course.Credits
        };
    }
    
    public static Course ToEntity(this CourseDto dto)
    {
        return new Course
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            Credits = dto.Credits
        };
    }
    
    
     

    public static EnrollmentDto ToDto(this Enrollment enrollment) => new()
    {
        Id = enrollment.Id,
        EnrolledOn = enrollment.EnrolledOn,
        StudentId = enrollment.StudentId,
        CourseId = enrollment.CourseId
    };

    public static Enrollment ToEntity(this EnrollmentDto dto)
    {
        return new Enrollment
        {
            Id = dto.Id,
            EnrolledOn = dto.EnrolledOn,
            StudentId = dto.StudentId,
            CourseId = dto.CourseId
        };
    }

    public static Student ToEntity(this StudentCreateDto dto)
    {
        return new Student
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DateOfBirth = dto.DateOfBirth
        };
    }

    public static Course ToEntity(this CourseCreateDto dto)
    {
        return new Course
        {
            Title = dto.Title,
            Description = dto.Description,
            Credits = dto.Credits
        };
    }

    public static Enrollment ToEntity(this EnrollmentCreateDto dto)
    {
        return new Enrollment
        {
            EnrolledOn = dto.EnrolledOn,
            StudentId = dto.StudentId,
            CourseId = dto.CourseId
        };
    }
}