using Microsoft.EntityFrameworkCore;
using University.Api.Data;
using University.Api.Models;
using University.Api.Repositories.Interfaces;

namespace University.Api.Repositories.Implementations;

public class CoureseRepository(UniversityDbContext dbContext) : ICourseRepository
{
    public async Task<IEnumerable<Course>> GetAllAsync()
    {
        return await dbContext.Courses.AsNoTracking().Include(c => c.Enrollments).ToListAsync();
    }

    public async Task<Course?> GetByIdAsync(int id)
    {
        return await dbContext.Courses.AsNoTracking().Include(c => c.Enrollments).FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Course> AddAsync(Course course)
    {
        dbContext.Courses.Add(course);
        await dbContext.SaveChangesAsync();
        return course;
    }

    public async Task<bool> UpdateAsync(Course course)
    {
        dbContext.Courses.Update(course);
        return await dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var course = await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == id);
        if (course is null)
        {
            return false;
        }
        dbContext.Courses.Remove(course);
        return await dbContext.SaveChangesAsync() > 0;
    }
}