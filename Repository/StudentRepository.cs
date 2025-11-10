using StudentManagementSystem.Model;
using System.Security.Cryptography;

namespace StudentManagementSystem.Repository
{
    public class StudentRepository:IStudentRepository
    {
        List<Student> students;
        public StudentRepository()
        {
            students = new List<Student>();
            Student s1 = new Student { Id = 1, Name = "Anuja", Age = 23, Mark = 98 };
            Student s2 = new Student { Id = 2, Name = "Adithya", Age = 22, Mark = 98.5 };
            students.Add(s1);
            students.Add(s2);
        }

        public void AddStudent(Student student)
        {
            students.Add(student);
        }

        public bool DeleteStudent(int id)
        {
            Student existingProduct = students.Find(x => x.Id == id);
            if (existingProduct != null)
            {
                students.Remove(existingProduct);
                return true;
            }
            return false;

        }

        public bool Deletestudent(int id)
        {
            throw new NotImplementedException();
        }

        public List<Student> GetAllStudents()
        {
            return students;
        }

    }
}
