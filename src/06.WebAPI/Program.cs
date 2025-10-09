
using MyApp.WebAPI.Data;
using Microsoft.EntityFrameworkCore;
// using MyApp.WebAPI.Extensions;
// // Import custom middleware dari folder Middleware
// using MyApp.WebAPI.Middleware;
// Import FluentValidation core library
using FluentValidation;
// Import FluentValidation ASP.NET Core integration
using FluentValidation.AspNetCore;
// Import System.Reflection untuk assembly operations
using System.Reflection;
using MyApp.WebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DlanguageDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// Add services to the container.
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.Configure<MailtrapSettings>(
    builder.Configuration.GetSection("Mailtrap")
);
builder.Services.AddSingleton<IEmailService, EmailService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IScheduleService, ScheduleService>();

builder.Services.AddScoped<ICartItemService, CartItemService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IPaymentMethodService, PaymentMethodService>();
builder.Services.AddScoped<IMyCourseService, MyCourseService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IInvoiceItemService, InvoiceItemService>();
builder.Services.AddScoped<IAuthService, AuthService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddAutoMapper(typeof(Program).Assembly);

builder.Services.AddControllers();
// builder.Services.AddSqlServerDatabase(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DlanguageDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();