using MyApp.BlazorUI.Components;
using MudBlazor.Services;
using MudBlazor;

var builder = WebApplication.CreateBuilder(args);

// MudBlazor Service
   builder.Services.AddMudServices(options =>
    {
        options.PopoverOptions.ThrowOnDuplicateProvider = false;
    });
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();



// Customize MudBlazor
builder.Services.AddSingleton(new MudTheme      
{
    PaletteLight = new PaletteLight
    {
        Primary = "#226957",
        Secondary = "#EA9E1F",
    },
    PaletteDark = new PaletteDark
    {
        Primary   = "#226957",
        Secondary = "#EA9E1F",
    },
    Typography = new Typography
    {
        Default = new DefaultTypography
        {
            FontFamily = new[] { "Montserrat", "system-ui", "sans-serif" }
        },
        
        
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
