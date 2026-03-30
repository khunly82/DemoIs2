using DemoIs2;
using DemoIs2.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");


builder.Services.AddScoped<MyService>();
builder.Services.AddScoped<ContactService>();
builder.Services.AddCascadingValue("Test", _ => 45);

builder.Services.AddScoped(sp => {
    var c = new HttpClient
    {
        BaseAddress = new Uri("https://ungoverning-sophie-psychoactive.ngrok-free.dev"),
    };
    c.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
    return c;
});


builder.Services.AddMudServices();

var app = builder.Build();

await app.RunAsync();
