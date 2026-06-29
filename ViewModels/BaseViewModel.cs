using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.ViewModels
{
    public class BaseViewModel
    {
        public User? LoginUser { get; set; }

        public string PageTitle { get; set; }

        public bool ShowMenu {  get; set; }

    }
}
