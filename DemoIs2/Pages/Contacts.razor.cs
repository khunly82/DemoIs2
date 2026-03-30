using DemoIs2.Services;
using DemoIs2.Shared.Components;
using DemoIs2.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace DemoIs2.Pages
{
    public partial class Contacts
    {
        [Inject]
        public required IDialogService DialogService { get; set; }

        [Inject]
        public required ContactService ContactService { get; set; }

        private List<Contact> _contacts = [];

        protected override async Task OnInitializedAsync()
        {
            _contacts = await ContactService.GetAsync();
            await base.OnInitializedAsync();
        }

        private async Task OpenDialogHandler()
        {
            var dialog = await DialogService.ShowAsync<AddContact>();
            var c = (await dialog.Result)?.Data as Contact;
            if(c != null)
            {
                _contacts.Add(c);
            }
        }
    }
}
