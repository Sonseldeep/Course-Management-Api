using Microsoft.EntityFrameworkCore;
using University.Api.Data;
using University.Api.Models;
using University.Api.Repositories.Interfaces;

namespace University.Api.Repositories.Implementations;

public class EnrollmentRepository(UniversityDbContext dbContext) : IEnrollmentRepository
{
    private readonly UniversityDbContext _dbContext = dbContext;

    public async Task<IEnumerable<Enrollment>> GetAllAsync()
    {
        return  await _dbContext.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .ToListAsync();
    }

    public async Task<Enrollment?> GetByIdAsync(int id)
    {
        return await _dbContext.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == id);
        ;

    }

    public async Task<Enrollment> AddAsync(Enrollment enrollment)
    {
        _dbContext.Enrollments.Add(enrollment);
        await _dbContext.SaveChangesAsync();
        return enrollment;
    }

    public async Task<bool> UpdateAsync(Enrollment enrollment)
    {
        _dbContext.Enrollments.Update(enrollment);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var enrollment = await _dbContext.Enrollments.FindAsync(id);
        if (enrollment is null)
        {
            return false;
        }
        _dbContext.Enrollments.Remove(enrollment);
        return await _dbContext.SaveChangesAsync() > 0;
    }
}