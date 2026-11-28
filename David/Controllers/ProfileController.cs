using David.Models;
using Microsoft.AspNetCore.Mvc;

namespace David.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult David()
        {
            var student = new StudentModel
            {
                Id = 1,
                FirstName = "David",
                MiddleName = "Torma",
                LastName = "Justiniano",
                Gender = "Male",
                Address = "B.18 L.18, Garnet St., Soldiers Hills III Subdivision, Tala, Caloocan City ",
                Age = 19,
                Birthday = "January 03, 2007",
                Citizenship = "Filipino",
                CivilStatus = "Single",
                Course = "Bachelor of Science in Computer Science",
                Block = "BSCS 2-2",
                University = "Polytechnic University of the Philippines - Sta. Mesa, Manila",
                Email = "justinianodavid0104@gmail.com",
                Github = "vid0103",
                Discord = "vid_0103",
                ContactNum = "+63 968 388 4873",
                Sports = "Volleyball, Badminton, Pickleball",
                Hobbies = "Gaming, Drawing, Listening to Music"
            };

            return View(student);
        }
        public IActionResult Rafael()
        {
            return View();
        }
    }
}
