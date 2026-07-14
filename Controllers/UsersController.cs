using Microsoft.AspNetCore.Mvc;
using Sandbox.Models;
using System.Security.Cryptography.X509Certificates;

namespace Sandbox.Controllers
{
    public class UsersController : Controller

    {

    private static List<User> users = new List<User>
{
    new User { Id = 1, Name = "Abdulmajeed", Email = "abmjeed@gmail.com", PhoneNumber = "0533028946" },
    new User { Id = 2, Name = "Ali", Email = "ali.129.moha@gmail.com", PhoneNumber = "0524728994" },
    new User { Id = 3, Name = "Mohammed", Email = "Malsarhani@gmail.com", PhoneNumber = "05839279304" },
    new User { Id = 4, Name = "Faisel", Email = "Ffas203hj@outlook.com", PhoneNumber = "0592034712" },
    new User { Id = 5, Name = "Talal", Email = "Tloahme8m@outlook.com", PhoneNumber = "0516820987" }
};
        [Route("List-Of-Users")]

        public IActionResult Index(int? id)
        {
           
           
            if(id.HasValue){ 
            users = users.Where(user => user.Id == id).ToList();
        }
            //يرسل البيانات إلى الـفيو
            return View(users);
        }

        [Route("jl")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            users.Add(user);

            return RedirectToAction("Index");
        }
    }
}
