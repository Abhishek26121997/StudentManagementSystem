using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories
{
    public interface IStudentRepository
    {
        Task<List<Students>> GetAll();

        Task<Students> GetById(int id);

        Task Add(Students student);

        Task Update(Students student);

        Task Delete(Students student);
    }
}
