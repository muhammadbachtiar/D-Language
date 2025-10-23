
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
using MyApp.WebAPI.Middleware;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Identity;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Configuration;
using MyApp.WebAPI.Repositories.Interfaces;
using MyApp.WebAPI.Repositories;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ================= LOGGING ==========
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/DLanguage-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Host.UseSerilog();
// ========== DATABASE ==========
builder.Services.AddDbContext<DlanguageDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ========== AUTOMAPPER ==========
builder.Services.AddAutoMapper(typeof(Program).Assembly);

// ========== MediatR ==========
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// ========== CONTROLLERS ==========
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers();

// ========== API DOCUMENTATION ==========
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new()
        {
            Title = "D-Language API",
            Version = "v1",
            Description = "API for D-Language Learning Platform"
        });

        // Add JWT Authentication to Swagger
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = @"JWT Authorization header using the Bearer scheme. 
                          Enter 'Bearer' [space] and then your token in the text input below.
                          Example: 'Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...'",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement()
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    },
                    Scheme = "oauth2",
                    Name = "Bearer",
                    In = ParameterLocation.Header,
                },
                new List<string>()
            }
        });
        var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
        c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
    });

// ========== JWT CONFIGURATION ==========
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
if (jwtSettings == null || string.IsNullOrEmpty(jwtSettings.SecretKey))
{
    throw new InvalidOperationException("JwtSettings is not configured properly in appsettings.json");
}
builder.Services.AddSingleton(jwtSettings);
// ========== EMAIL CONFIGURATION ==========
var emailSettings = builder.Configuration.GetSection("EmailSettings").Get<EmailSettings>();
if (emailSettings == null)
{
    throw new InvalidOperationException("EmailSettings is not configured properly in appsettings.json");
}
builder.Services.AddSingleton(emailSettings);

// ========== APP SETTINGS ==========
var appSettings = builder.Configuration.GetSection("AppSettings").Get<AppSettings>();
if (appSettings == null)
{
    throw new InvalidOperationException("AppSettings is not configured properly in appsettings.json");
}
builder.Services.AddSingleton(appSettings);

// ========== ASP.NET CORE IDENTITY ==========
builder.Services.AddIdentity<User, IdentityRole<int>>(options =>
{
    // Password settings
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings (protect against brute force attacks)
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = true; 
})
.AddEntityFrameworkStores<DlanguageDbContext>()
.AddDefaultTokenProviders();

// ========== JWT AUTHENTICATION ==========
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = jwtSettings.ValidateIssuer,
        ValidateAudience = jwtSettings.ValidateAudience,
        ValidateLifetime = jwtSettings.ValidateLifetime,
        ValidateIssuerSigningKey = jwtSettings.ValidateIssuerSigningKey,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
        ClockSkew = TimeSpan.FromMinutes(jwtSettings.ClockSkew)
    };
});
builder.Services.AddAuthorization(AuthorizationPolicies.ConfigurePolicies);

// ========== REGISTER SERVICES ==========
//builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
// builder.Services.AddScoped<ICategoryService, CategoryService>();
// builder.Services.AddScoped<IUserService, UserService>();
// builder.Services.AddScoped<IScheduleService, ScheduleService>();
// builder.Services.AddScoped<ICartItemService, CartItemService>();
// builder.Services.AddScoped<ICourseService, CourseService>();
//builder.Services.AddScoped<ICartService, CartService>();
//builder.Services.AddScoped<IPaymentMethodService, PaymentMethodService>();
//builder.Services.AddScoped<IMyCourseService, MyCourseService>();
//builder.Services.AddScoped<IInvoiceService, InvoiceService>();
//builder.Services.AddScoped<IInvoiceItemService, InvoiceItemService>();
// builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IEmailService, EmailService>();


builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartItemRepository, CartItemRepository>();
builder.Services.AddScoped<IPaymentMethodRepository, PaymentMethodRepository>();
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
builder.Services.AddScoped<IInvoiceItemRepository, InvoiceItemRepository>();
builder.Services.AddScoped<IMyCourseRepository, MyCourseRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IScheduleRepository, ScheduleRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();

// ========== CORS ==========
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Add Middleware
// app.UseMiddleware<ApiExceptionMiddleware>();
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();


// ========== DATABASE INITIALIZATION ==========
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    
    try
    {
        var context = services.GetRequiredService<DlanguageDbContext>();
        var userManager = services.GetRequiredService<UserManager<User>>();
        //var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();

        logger.LogInformation("Checking database...");
        
        await context.Database.EnsureCreatedAsync();
        
        logger.LogInformation("Database ready.");
        
        // if (!await roleManager.RoleExistsAsync("User"))
        // {
        //     await roleManager.CreateAsync(new IdentityRole<int>("User"));
        //     logger.LogInformation("✅ Role 'User' created");
        // }
        
        // if (!await roleManager.RoleExistsAsync("Admin"))
        // {
        //     await roleManager.CreateAsync(new IdentityRole<int>("Admin"));
        //     logger.LogInformation("✅ Role 'Admin' created");
        // }
        
        // Seed users jika belum ada
        if (!userManager.Users.Any())
        {
            logger.LogInformation("Seeding initial users...");

            var adminUser = new User
            {
                UserName = "admin@dlanguage.com",
                Email = "admin@dlanguage.com",
                Name = "Admin",
                Role = UserRole.Admin,
                IsActive = true,
                EmailConfirmed = true,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            var adminResult = await userManager.CreateAsync(adminUser, "Admin@123");

            if (adminResult.Succeeded)
            {
                //await userManager.AddToRoleAsync(adminUser, "Admin");
                logger.LogInformation("✅ Admin user created: {Email}", adminUser.Email);
            }
            else
            {
                logger.LogError("❌ Failed to create admin: {Errors}",
                    string.Join(", ", adminResult.Errors.Select(e => e.Description)));
            }

            var normalUser = new User
            {
                UserName = "user@dlanguage.com",
                Email = "user@dlanguage.com",
                Name = "Normal User",
                Role = UserRole.User,
                IsActive = true,
                EmailConfirmed = true,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            var userResult = await userManager.CreateAsync(normalUser, "User@123");

            if (userResult.Succeeded)
            {
                //await userManager.AddToRoleAsync(normalUser, "User");
                
                // ✅ CREATE CART untuk normal user
                var userCart = new Cart
                {
                    UserId = normalUser.Id,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                };
                context.Carts.Add(userCart);
                await context.SaveChangesAsync();
                
                logger.LogInformation("✅ Normal user created: {Email} (WITH CART)", normalUser.Email);
            }
            else
            {
                logger.LogError("❌ Failed to create user: {Errors}",
                    string.Join(", ", userResult.Errors.Select(e => e.Description)));
            }
        }
        else
        {
            logger.LogInformation("Users already exist. Skipping seed.");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "❌ An error occurred while initializing the database.");
        throw;
    }
}

// ========== MIDDLEWARE PIPELINE ==========
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

 // IMPORTANT: Authentication must come before Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();