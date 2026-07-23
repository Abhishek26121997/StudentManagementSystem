using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories
{
    public class StudentRepository: IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Students>> GetAll()
        {
            return await _context.Student.ToListAsync();
        }

        public async Task<Students> GetById(int id)
        {
            return await _context.Student.FindAsync(id);
        }

        public async Task Add(Students student)
        {
            await _context.Student.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Students student)
        {
            _context.Student.Update(student);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Students student)
        {
            _context.Student.Remove(student);
            await _context.SaveChangesAsync();
        }
    }
}
