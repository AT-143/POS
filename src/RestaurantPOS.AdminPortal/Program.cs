using RestaurantPOS.AdminPortal.Components;
using RestaurantPOS.Application.DependencyInjection;
using RestaurantPOS.Application.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRestaurantPosApplication(builder.Configuration, RestaurantPosHostRole.AdminPortal);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.MapRestaurantPosEndpoints();

app.Run();

public partial class Program;