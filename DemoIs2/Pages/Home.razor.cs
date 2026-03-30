using DemoIs2.Services;
using Microsoft.AspNetCore.Components;

namespace DemoIs2.Pages
{
    public partial class Home
    {
        private string _name = "Khun";

        [Inject]
        public required MyService MyInstance { get; set; }

        private void ClickHandler(string name)
        {

        }
    }
}
