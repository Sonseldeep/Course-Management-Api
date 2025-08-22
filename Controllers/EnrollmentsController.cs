using Microsoft.AspNetCore.Mvc;
using University.Api.DTOs;
using University.Api.Mapping;
using University.Api.Repositories.Interfaces;

namespace University.Api.Controllers;

[ApiController]
public class EnrollmentsController(IEnrollmentRepository enrollmentRepository) : ControllerBase
{
    private readonly IEnrollmentRepository _enrollmentRepository = enrollmentRepository;

    [HttpGet("api/enrollments")]
    public async Task<ActionResult<IEnumerable<EnrollmentDto>>> GetEnrollments()
    {
        var enrollments = await _enrollmentRepository.GetAllAsync();
        return Ok(enrollments.Select(e => e.ToDto()));
    }

    [HttpGet("api/enrollments/{id:int}")]
    public async Task<ActionResult<EnrollmentDto>> GetById([FromRoute] int id)
    {
        var enrollment = await _enrollmentRepository.GetByIdAsync(id);
        return enrollment is null 
            ? NotFound() 
            : Ok(enrollment.ToDto());
    }

    [HttpPost("api/enrollments")]
    public async Task<ActionResult<EnrollmentDto>> Create([FromBody] EnrollmentCreateDto enrollmentCreateDto)
    {
        var enrollment = await _enrollmentRepository.AddAsync(enrollmentCreateDto.ToEntity());
        return CreatedAtAction(nameof(GetById), new { id = enrollment.Id }, enrollment.ToDto());
    }

    [HttpPut("api/enrollments/{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] EnrollmentDto enrollmentDto)
    {
        if (id != enrollmentDto.Id)
        {
            return BadRequest();
        }

        var existingEnrollment = await _enrollmentRepository.GetByIdAsync(id);
        if (existingEnrollment is null)
        {
            return NotFound();
        }
        var updated = enrollmentDto.ToEntity();
        updated.Id = id;
        var success = await _enrollmentRepository.UpdateAsync(updated);
        return success ? NoContent() : StatusCode(500);
    }

    [HttpDelete("api/enrollments/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var success = await _enrollmentRepository.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }
}