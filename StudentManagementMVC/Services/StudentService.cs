using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using StudentManagementMVC.Data;
using StudentManagementMVC.Models;

namespace StudentManagementMVC.Services
{
    public class StudentService : IStudentServices
    {
        private readonly AppDbContext context;
        public StudentService(AppDbContext context) { 
        this.context = context;
        }

        public async Task AddAsync(Student student)
        {
            context.Students.Add(student);
            await  context.SaveChangesAsync();
        }

        public  async Task<bool> DeleteAsync(int id)
        {
            var Student =await context.Students.FindAsync(id);
            if (Student == null) { 
            return false;
            }
            context.Students.Remove(Student);
           await context.SaveChangesAsync();
            return true;
        }

        public async Task< List<Student>> GetAllAsync()
        {
            return await context.Students.ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await context.Students.FindAsync(id);
        }

        public async Task UpdateAsync(Student student)
        {
           var existingStudent =await context.Students.FindAsync(student.Id);
            if (existingStudent == null) {
                return;
            }
            existingStudent.Name = student.Name;
            existingStudent.Age = student.Age;
           await context.SaveChangesAsync();
        }
    }
}
