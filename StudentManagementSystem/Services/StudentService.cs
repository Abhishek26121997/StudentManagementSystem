using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories;

namespace StudentManagementSystem.Services
{
    public class StudentService:IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Students>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<Students> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task Add(Students student)
        {
            student.CreatedDate = DateTime.Now;

            await _repo.Add(student);
        }

        public async Task Update(Students student)
        {
            await _repo.Update(student);
        }

        public async Task Delete(int id)
        {
            var student = await _repo.GetById(id);

            if (student != null)
                await _repo.Delete(student);
        }
    }
}
