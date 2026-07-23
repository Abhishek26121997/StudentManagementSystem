using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services
{
    public interface IStudentService
    {
        Task<List<Students>> GetAll();

        Task<Students> GetById(int id);

        Task Add(Students student);

        Task Update(Students student);

        Task Delete(int id);
    }
}
