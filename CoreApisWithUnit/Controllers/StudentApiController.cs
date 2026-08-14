using CoreApisWithUnit.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreApisWithUnit.Controllers
{
   // [Route("api/[controller]")]
    [ApiController]
    public class StudentApiController : ControllerBase
    {
        public static List<Student> studentlist = new List<Student>()
        {
             new Student{ RollNo=1, StudentName="Ajay", Qualification="BE", Percentage=89 },
             new Student{ RollNo=2, StudentName="Divya", Qualification="ME", Percentage=79 },
             new Student{ RollNo=3, StudentName="Mahesh", Qualification="BA", Percentage=34 },
             new Student{ RollNo=4, StudentName="Anita", Qualification="BBA", Percentage=45 },
             new Student{ RollNo=5, StudentName="Vijay", Qualification="BCOM", Percentage=67 },
             new Student{ RollNo=6, StudentName="Sagar", Qualification="BA", Percentage=82 },
             new Student{ RollNo=7, StudentName="Sunita", Qualification="BSC", Percentage=49 }
        };

        [HttpGet]
        [Route("api/student")]
        public List<Student> GetAll()
        {
            return studentlist;
        }

        [HttpGet]
        [Route("api/student/{id}")]
        public  Student  GetByRno(int id)
        {
            return studentlist.FirstOrDefault(e=>e.RollNo.Equals(id));
        }

        [HttpPost]
        [Route("api/student")]
        public string AddStudent(Student st)
        {
            studentlist.Add(st);
            return "Student Added Successfully";
        }
    }
}
