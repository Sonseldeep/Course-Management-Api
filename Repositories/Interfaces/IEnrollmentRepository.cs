using University.Api.Models;

namespace University.Api.Repositories.Interfaces;

public interface IEnrollmentRepository
{
    Task<IEnumerable<Enrollment>> GetAllAsync();
    Task<Enrollment?> GetByIdAsync(int id);
    Task<Enrollment> AddAsync(Enrollment enrollment);
    Task<bool> UpdateAsync(Enrollment enrollment);
    Task<bool> DeleteAsync(int id);
}