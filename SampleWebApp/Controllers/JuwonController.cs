using Microsoft.AspNetCore.Mvc;
using SampleWebApp.Models;

namespace SampleWebApp.Controllers
{
    public class JuwonController : Controller
    {
        public IActionResult Index()
        {
            int x = 24;
            int y = 5;
            int result = x + y;
            ViewBag.Value = result;
            return View();
        }
        public IActionResult UserData()
        {
            ViewData["FirstName"] = "Adejuwon";
            ViewData["LastName"] = "Olanrewaju";
            return View();
        }
        public IActionResult Student()
        {
            Student students = new Student
            {
                Id = 1,
                Name = "Adejuwon",
                Age = 18,
                Gender = "Male"
            };
            return View(students);
        }
        public IActionResult Allstudents()
        {
            List<Student> students = new List<Student>
            {
                new Student {Id = 1, Name = "Adejuwon", Age = 18, Gender = "Male"},
                new Student {Id = 2, Name = "Precious", Age = 20, Gender = "Female" },
                new Student {Id = 3, Name = "Enoch", Age = 18, Gender = "Male" },
                new Student {Id = 4, Name = "Jegede", Age = 22, Gender = "Male" },
                new Student {Id = 5, Name = "emma", Age = 18, Gender = "Male" },
                new Student {Id = 6, Name = "isreal", Age = 18, Gender = "Male" },
                new Student {Id = 7, Name = "bayo", Age = 18, Gender = "Male" },
                new Student {Id = 8, Name = "ola", Age = 18, Gender = "Male" }
            };
            return View(students);
        }
    }
}
