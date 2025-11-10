using StudentManagementSystem.Model;
namespace StudentManagementSystem.Repository
{
    public interface IStudentRepository
    {
        List<Student> GetAllStudents();
        void AddStudent(Student student);
        bool Deletestudent(int id);
    }
}
