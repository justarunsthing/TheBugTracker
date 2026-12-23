using MudBlazor.Services;
using TheBugTracker.Client.Services;
using TheBugTracker.Client.Interfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ApexCharts;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddMudServices();
builder.Services.AddApexCharts();

builder.Services.AddScoped<IProjectDTOService, WASMProjectDTOService>();
builder.Services.AddScoped<ICompanyDTOService, WASMCompanyDTOService>();
builder.Services.AddScoped<ITicketDTOService, WASMTicketDTOService>();
builder.Services.AddScoped<IInviteDTOService, WASMInviteDTOService>();
builder.Services.AddScoped<INotificationDTOService, WASMNotificationDTOService>();

await builder.Build().RunAsync();