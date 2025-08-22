using Microsoft.EntityFrameworkCore;
using University.Api.Data;
using University.Api.Models;
using University.Api.Repositories.Interfaces;

namespace University.Api.Repositories.Implementations;

public class StudentRepository(UniversityDbContext dbContext) : IStudentRepository
{
    public async Task<IEnumerable<Student>> GetAllAsync()
    {
        return await dbContext.Students.AsNoTracking().Include(s => s.Enrollments).ToListAsync();
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        return await dbContext.Students.AsNoTracking().Include(s => s.Enrollments).FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Student> AddAsync(Student student)
    {
       dbContext.Students.Add(student);
       await  dbContext.SaveChangesAsync();
        return student;
    }

    public async Task<bool> UpdateAsync(Student student)
    {
        dbContext.Students.Update(student);
        return await dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await dbContext.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (student is null)
        {
            return false;
        }
        dbContext.Students.Remove(student);
        return await dbContext.SaveChangesAsync() > 0;
    }
}