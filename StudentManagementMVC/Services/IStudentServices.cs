using StudentManagementMVC.Models;

namespace StudentManagementMVC.Services
{
    public interface IStudentServices
    {
       Task< List<Student>> GetAllAsync();
       Task< Student?> GetByIdAsync(int id);
        Task AddAsync(Student student);
      Task UpdateAsync(Student student);
        Task<bool> DeleteAsync(int id );
    }
}
