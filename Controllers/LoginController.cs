using InventoryManagementSystem.ViewModels;
using InventoryManagement.DB;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Resources;

namespace InventoryManagementSystem.Controllers

{
    public class LoginController : Controller
    {
       public IActionResult Index() 
       { 
            return View(); 
       }

        [HttpPost]
        public IActionResult Auth(string empId, string password)
        {
            if(string.IsNullOrWhiteSpace(empId) || string.IsNullOrWhiteSpace(password))
            {
                return Json(new
                {
                    success = false,
                    message = Message.MSG0010.Replace("{0}", Invm001.EmployeeId).Replace("{1}", Invm001.Password)

                });
            }

            if (empId == "admin123" && password == "123456")
            {
                //add session
                HttpContext.Session.SetString("EmployeeId", empId);

                return Json(new
                {
                    success = true,
                    message ="",
                    redirectUrl = Url.Action("Index", "Home")
                });
            }

            else
            {
                return Json(new
                {
                    success = false,
                    message = Message.MSG0003

                });
            }
        }

    }
}
