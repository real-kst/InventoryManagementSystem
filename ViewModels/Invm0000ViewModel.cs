using InventoryManagementSystem.Resources;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagementSystem.ViewModels
{
    public class Invm0000ViewModel : BaseViewModel
    {
        [Required(ErrorMessageResourceName = "MSG0004", ErrorMessageResourceType =typeof(Message))]
        [StringLength(8, ErrorMessageResourceName = "MSG0011", ErrorMessageResourceType = typeof(Message), MinimumLength =6)]

        public string EmployeeId { get; set; }

        [Required(ErrorMessageResourceName = "MSG0004", ErrorMessageResourceType =typeof(Message))]
        [StringLength(8, ErrorMessageResourceName = "MSG0011", ErrorMessageResourceType =typeof(Message), MinimumLength =6)]
        public string Password {  get; set; }
    }
}
