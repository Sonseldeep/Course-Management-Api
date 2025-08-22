using University.Api.Models;

namespace University.Api.Repositories.Interfaces;

public interface IStudentRepository
{
   Task<IEnumerable<Student>>  GetAllAsync();
   Task<Student?> GetByIdAsync(int id);
   Task<Student> AddAsync(Student student);
   Task<bool> UpdateAsync(Student student);
   Task<bool> DeleteAsync(int id);
}