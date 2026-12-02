using Microsoft.AspNetCore.Mvc;
using MVC_Application.Models;
using System.Diagnostics;

namespace MVC_Application.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            StudentModel student = new StudentModel();
            student.ID = 1;
            student.FirstName = "JP";
            student.MiddleName = "C";
            student.LastName = "Soliven";
            student.Address = " Pasig City";

            student.FirstName = "Sir Eugene";
            student.MiddleName = "Andrew";
            student.LastName = "Bato";
            student.Address = "Sta. Mesa";

            return View(student);
        }

            
            public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Xigrid()
        {
            Xigrid xigrid = new Xigrid();
         
            xigrid.FirstName = "Xigrid Micah";
            xigrid.MiddleName = "Gianan";
            xigrid.LastName = "Caharian";
            xigrid.Address = "Deparo, Caloocan City";
            xigrid.Age = "20";
            xigrid.School = "Polytechnic University of the Philippines";
            xigrid.Music = "I love music";

            return View(xigrid);
        }

        public IActionResult carmela()
        {
            StudentModel student = new StudentModel();
            student.ID = 1;
            student.FirstName = "Carmela";
            student.MiddleName = "Pestilos";
            student.LastName = "Daza";
            student.Address = "Quezon City";

            return View(student);
        }
        public IActionResult james()
        {
            StudentModel student = new StudentModel();
            student.ID = 2;
            student.FirstName = "James Paul";
            student.MiddleName = "Castillo";
            student.LastName = "Soliven";
            student.Address = "Pasig City";

            return View(student);
        }

        public IActionResult James()
        {
            James james = new James();
            james.ID = 1;
            james.FirstName = "James Paul";
            james.MiddleName = "Castillo";
            james.LastName = "Soliven";
            james.Address = "Pasig City";
            james.Age = "19";
            james.School = "Polytechnic University of the Philippines";

            return View(james);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

