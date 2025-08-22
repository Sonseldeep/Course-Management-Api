using Microsoft.AspNetCore.Mvc;
using University.Api.DTOs;
using University.Api.Mapping;
using University.Api.Repositories.Interfaces;

namespace University.Api.Controllers;

[ApiController]
public class StudentsController(IStudentRepository studentRepository) : ControllerBase
{
    [HttpGet("api/students")]
    public async Task<ActionResult<IEnumerable<StudentDto>>> GetAll()
    {
        var students = await studentRepository.GetAllAsync();
        return Ok(students.Select(s => s.ToDto()));
    }

    [HttpGet("api/students/{id:int}")]
    public async Task<ActionResult<StudentDto>> GetById( [FromRoute] int id)
    {
        var student = await studentRepository.GetByIdAsync(id);
        
        return student is null 
            ? NotFound()
            : Ok(student.ToDto());
    }

    [HttpPost("api/students")]
    public async Task<ActionResult<StudentDto>> Create([FromBody] StudentCreateDto studentCreateDto)
    {
        var student = await studentRepository.AddAsync(studentCreateDto.ToEntity());
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student.ToDto());
    }

    [HttpPut("api/students/{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] StudentDto studentDto)
    {
        if (id != studentDto.Id)
        {
            return BadRequest();
        }
        var existingStudent = await studentRepository.GetByIdAsync(id);
        if (existingStudent is null)
        {
            return NotFound();
        }
        var updated = studentDto.ToEntity();
        updated.Id = id; 
        var success = await studentRepository.UpdateAsync(updated);
        return success ? NoContent() : StatusCode(500);
    }

    [HttpDelete("api/students/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var existingStudent = await studentRepository.DeleteAsync(id);
        return existingStudent ? NoContent() : NotFound();
    }
}