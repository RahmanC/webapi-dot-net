using Microsoft.AspNetCore.Mvc;

namespace MyFirstWebAPI.Controllers;


[ApiController]
[Route("[controller]")]
public class StudentController : ControllerBase
{
    private static List<Student> _students = new List<Student>()
    {
        new Student
        {
            Id = 1,
            Name = "Muheeb",
            Age = 20,
            Gender = "Male"
        },
        new Student
        {
            Id = 2,
            Name = "Barakah",
            Age = 22,
            Gender = "Female"
        },
        new Student
        {
            Id = 3,
            Name = "Lekan",
            Age = 23,
            Gender = "Male"
        },
        new Student
        {
            Id = 4,
            Name = "Fatimah",
            Age = 21,
            Gender = "Female"
        },
        new Student
        {
            Id = 5,
            Name = "Ademola",
            Age = 20,
            Gender = "Male"
        }
    };
    
    // Get All Students
    [HttpGet("get-all-students")]
    public ActionResult <IEnumerable<Student>> Get()
    {
        return Ok(_students);
    }
    
    // Get Student by Id
    [HttpGet("get-student-by-id/{id}")]
    public ActionResult<Student> Get(int id)
    {
        var student = _students.FirstOrDefault(x => x.Id == id);
        if (student == null)
        {
            return NotFound($"Student with id: {id} not found");
        }
        return Ok(student);
    }
    
    // Create new Student
    [HttpPost("create-student")]
    public ActionResult<Student> CreateStudent(CreateStudentDto request)
    {
        var student = new Student
        {
            Id = _students.Max(x => x.Id) + 1,
            Name = request.Name,
            Age = request.Age,
            Gender = request.Gender
        };
            _students.Add(student);
            return Ok(student);
    }
    
    // Update a student detail
    [HttpPut("update-student/{id}")]
    public ActionResult UpdateStudent(int id, CreateStudentDto request)
    {
        var student = _students.FirstOrDefault(x => x.Id == id);
        if (student == null)
        {
            return NotFound($"Student with id: {id} not found");
        }

        student.Name = request.Name;
        student.Age = request.Age;
        student.Gender = request.Gender;
        return Ok(student);
    }
    
    // Delete a student
    [HttpDelete("delete-student/{id}")]
    public ActionResult DeleteStudent(int id)
    {
        var student = _students.FirstOrDefault(x => x.Id == id);
        if (student == null)
        {
            return NotFound($"Student with id: {id} not found");
        }
        _students.Remove(student);
        return Ok($"Student with id: {id} has been deleted successfully");
    }
   
}