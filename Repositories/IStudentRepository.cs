

using student_api.Models;

namespace student_api.Repositories
{
    public interface IStudentRepository
    {
        Task <List<Student>> GetAllAsync();
        Task <Student> AddAsync(Student student);

    }
}