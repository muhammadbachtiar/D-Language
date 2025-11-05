using MyApp.BlazorUI.Components;
using MudBlazor.Services;
using MudBlazor;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using MyApp.BlazorUI.Services.Auth;
using MyApp.BlazorUI.Services.Api;
using MyApp.BlazorUI.Services.State;
using FluentValidation;
using MyApp.BlazorUI.Validators;
using Microsoft.AspNetCore.Authorization;
using MyApp.Client.ApiClients;
using MyApp.Client.ApiClients.Interfaces;
using MyApp.Client.ApiClients.Auth;
using MyApp.Dtos.Validators;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<EditUserDialogValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<AddUserDialogValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<ResetPasswordModelValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<NewPasswordModelValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<AddCategoryDialogValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<EditCategoryDialogValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<AddCourseDialogValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<EditCourseDialogValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<AddPaymentDialogValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<EditPaymentDialogValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<ScheduleDialogValidator>();


// MudBlazor Service
builder.Services.AddMudServices(options =>
    {
        options.PopoverOptions.ThrowOnDuplicateProvider = false;
    });

// Add Blazored LocalStorage
builder.Services.AddBlazoredLocalStorage();

// Add minimal authentication for Blazor Server (required by authorization middleware)
// builder.Services.AddAuthentication("Cookies")
//     .AddCookie("Cookies", options =>
//     {
//         options.LoginPath = "/login";
//         options.LogoutPath = "/logout";
//         options.AccessDeniedPath = "/access-denied";
//     });

// Add Authorization
builder.Services.AddAuthenticationCore();
builder.Services.AddAuthorizationCore(options =>
{
    // Set fallback policy to not require authentication for HTTP pipeline
    options.FallbackPolicy = null;
});
builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, BlazorAuthorizationMiddlewareResultHandler>();
// Add Cascade auth state
builder.Services.AddCascadingAuthenticationState();



// Configure HttpClient for API calls
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5099")
});

// Add Authentication Services
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
builder.Services.AddScoped<CustomAuthStateProvider>();


builder.Services.AddScoped<IAuthApiClient, AuthApiClient>();
builder.Services.AddScoped<IUserApiClient, UserApiClient>();
builder.Services.AddScoped<IPaymentMethodApiClient, PaymentMethodApiClient>();
builder.Services.AddScoped<IDashboardApiClient, DashboardApiClient>();
builder.Services.AddScoped<ICourseApiClient, CourseApiClient>();
builder.Services.AddScoped<IScheduleApiClient, ScheduleApiClient>();
builder.Services.AddScoped<ICategoryApiClient, CategoryApiClient>();
builder.Services.AddScoped<ICheckoutClient, CheckoutClient>();
builder.Services.AddScoped<IInvoiceClient, InvoiceClient>();
builder.Services.AddScoped<IMyCourseClient, MyCourseClient>();

// builder.Services.AddScoped<IAuthService, AuthService>();
// builder.Services.AddScoped<IUserApiService, UserApiService>();
// builder.Services.AddScoped<IPaymentMethodApiService, PaymentMethodApiService>();
// builder.Services.AddScoped<IDashboardApiService, DashboardApiService>();
// builder.Services.AddScoped<ICourseApiService, CourseApiService>();
// builder.Services.AddScoped<IScheduleApiService, ScheduleApiService>();
// builder.Services.AddScoped<ICategoryApiService, CategoryApiService>();
// builder.Services.AddScoped<IMyCourseService, MyCourseService>();
// builder.Services.AddScoped<ICheckoutService, CheckoutService>();
// builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IClassDetailService, ClassDetailService>();
builder.Services.AddScoped<IUserProfileService, UserProfileService>();

// Customize MudBlazor
builder.Services.AddSingleton(AppTheme);

builder.Services.AddSingleton<CartState>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

public partial class Program
{
    private static readonly MudTheme AppTheme = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#226957",
            Secondary = "#EA9E1F",
        },
        PaletteDark = new PaletteDark
        {
            Primary = "#226957",
            Secondary = "#EA9E1F",
        },
        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = new[] { "Montserrat", "system-ui", "sans-serif" }
            }
        }
    };
}