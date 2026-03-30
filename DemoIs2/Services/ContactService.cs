using DemoIs2.Shared.Models;
using Newtonsoft.Json;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace DemoIs2.Services
{
    public class ContactService(HttpClient httpClient)
    {
        public async Task<List<Contact>> GetAsync()
        {
            return await httpClient.GetFromJsonAsync<List<Contact>>("/contacts")
                ?? throw new HttpRequestException();

            //var result = await httpClient.GetAsync("/contacts");
            //if(result.IsSuccessStatusCode)
            //{
            //    return await result.Content.ReadFromJsonAsync<List<Contact>>();
            //}
        }

        public async Task<Contact> AddAsync(Contact c)
        {
            var result = await httpClient.PostAsJsonAsync<Contact>("/contacts", c);
            if(result.IsSuccessStatusCode)
            {
                return (await result.Content.ReadFromJsonAsync<Contact>())!;
            }
            throw new HttpRequestException(await result.Content.ReadAsStringAsync());
        }

        public async Task<Contact> EditAsync(Contact c)
        {
            var result = await httpClient.PutAsJsonAsync<Contact>("/contacts/" + c.Id, c);
            if (result.IsSuccessStatusCode)
            {
                return (await result.Content.ReadFromJsonAsync<Contact>())!;
            }
            throw new HttpRequestException(await result.Content.ReadAsStringAsync());
        }
    }
}
