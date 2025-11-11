using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TodoAppFrontend;
using TodoAppFrontend.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient để kết nối với API
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5157";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

// Đăng ký services
builder.Services.AddScoped<TodoService>();
builder.Services.AddScoped<UserService>();

await builder.Build().RunAsync();
