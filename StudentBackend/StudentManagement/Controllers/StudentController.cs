using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApi.Data;
using StudentApi.Models;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _db;

        public StudentController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            return Ok(_db.Students.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            return Ok(_db.Students.Find(id));
        }

        [HttpPost]
        public IActionResult CreateStudent(Student student)
        {
            _db.Students.Add(student);
            _db.SaveChanges();
            return Ok("Student Added");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student student)
        {
            var existing = _db.Students.Find(id);
            if (existing == null) return NotFound();

            existing.Name = student.Name;
            existing.Class = student.Class;
            existing.Section = student.Section;

            _db.SaveChanges();
            return Ok("Updated");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var existing = _db.Students.Find(id);
            if (existing == null) return NotFound();

            _db.Students.Remove(existing);
            _db.SaveChanges();
            return Ok("Deleted");
        }
    }
}
