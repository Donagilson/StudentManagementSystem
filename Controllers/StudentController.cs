using StudentManagementSystem.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Repository;

namespace StudentManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        IStudentRepository studentRepository;
        public StudentController(IStudentRepository studentRepository)
        {
            this.studentRepository = studentRepository;
            
        }
        [HttpGet]
        public IActionResult GetStudents()
        {
            StudentRepository studentRepository = new StudentRepository();
            return Ok(studentRepository.GetAllStudents());

        }
        [HttpPost]
        public IActionResult AddallStudent(Student students)
        {
            studentRepository.AddStudent(students);
            return Ok("Student Added successfully");
        }


        [HttpDelete("{id}")]
        public IActionResult Deletestudent(int id)
        {
            bool isDeleted = studentRepository.Deletestudent(id);
            if (isDeleted)
            {
                return Ok($"student with{id} is removed");
            }
            return NotFound($"student with{id} does not exist");
        }


    }
}
