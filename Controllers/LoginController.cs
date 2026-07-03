using InventoryManagementSystem.ViewModels;
using InventoryManagement.DB;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem.Controllers

{
    public class LoginController : Controller
    {
       public IActionResult Index() 
       { 
            return View(); 
       }


        public IActionResult Auth(Invm0000ViewModel vm)
        {
            if(string.IsNullOrWhiteSpace(vm.EmployeeId) || string.IsNullOrWhiteSpace(vm.Password))
            {
                return Json(new
                {
                    success = false,
                    message = ""

                });
            }

            if (vm.EmployeeId == "admin" && vm.Password == "1234")
            {
                //add session
                HttpContext.Session.SetString("EmployeeId", vm.EmployeeId);

                return RedirectToAction("Index", "Home");
            }

            else
            {
                return Json(new
                {
                    success = false,
                    message = ""

                });
            }
            
        }

    }
}
