using Microsoft.AspNetCore.Mvc;
using University.Api.DTOs;
using University.Api.Mapping;
using University.Api.Repositories.Interfaces;

namespace University.Api.Controllers;

[ApiController]
public class CourseController(ICourseRepository courseRepository) : ControllerBase
{
    [HttpGet("api/courses")]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetAll()
    {
        var courses = await courseRepository.GetAllAsync();
        return Ok(courses.Select(c => c.ToDto()));
    }

    [HttpGet("api/courses/{id:int}")]
    public async Task<ActionResult<CourseDto>> GetById([FromRoute] int id)
    {
        var course = await courseRepository.GetByIdAsync(id);
        
        return course is null 
            ? NotFound()
            : Ok(course.ToDto());
    }

    [HttpPost("api/courses")]
    public async Task<ActionResult<CourseDto>> Create([FromBody] CourseCreateDto courseCreateDto)
    {
        var course = await courseRepository.AddAsync(courseCreateDto.ToEntity());
        return CreatedAtAction(nameof(GetById), new { id = course.Id }, course.ToDto());
    }

    [HttpPut("api/courses/{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] CourseDto courseDto)
    {
        if (id != courseDto.Id)
        {
            return BadRequest();
        }
        var existingCourse = await courseRepository.GetByIdAsync(id);
        if (existingCourse is null)
        {
            return NotFound();
        }
        var updated = courseDto.ToEntity();
        updated.Id = id; 
        var success = await courseRepository.UpdateAsync(updated);
        return success ? NoContent() : StatusCode(500);
    }


    [HttpDelete("api/courses/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var success = await courseRepository.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }
    
}