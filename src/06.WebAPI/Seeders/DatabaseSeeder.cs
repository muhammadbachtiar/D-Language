using Microsoft.AspNetCore.Identity;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Seeders
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(
            IServiceProvider services,
            ILogger logger)
        {
            var context = services.GetRequiredService<DlanguageDbContext>();
            var userManager = services.GetRequiredService<UserManager<User>>();

            try
            {
                logger.LogInformation("Starting database seeding...");

                await context.Database.EnsureCreatedAsync(); 
                logger.LogInformation("Database ready.");

                // Seed Users
                await SeedUsersAsync(userManager, context, logger);

                // Seed Courses
                await SeedCoursesAsync(context, logger);

                // Seed Schedules
                await SeedSchedulesAsync(context, logger);

                // Seed Invoices (after users are created)
                await SeedInvoicesAsync(context, logger);

                logger.LogInformation("Database seeding completed successfully!");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred during database seeding.");
                throw;
            }
        }

        private static async Task SeedUsersAsync(
            UserManager<User> userManager,
            DlanguageDbContext context,
            ILogger logger)
        {
            if (userManager.Users.Any())
            {
                logger.LogInformation("Users already exist. Skipping user seed.");
                return;
            }

            logger.LogInformation("Seeding users...");

            var userNames = new[] 
            { 
                "User", "User Satu", "User Dua", "User Tiga", "User Empat", 
                "User Lima", "User Enam", "User Tujuh", "User Delapan", "User Sembilan", "User Sepuluh" 
            };

            var users = new List<(User User, string Password)>
            {
                // Admin
                (new User
                {
                    UserName = "admin@dlanguage.com",
                    Email = "admin@dlanguage.com",
                    Name = "Admin System",
                    Role = UserRole.Admin,
                    IsActive = true,
                    EmailConfirmed = true,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                }, "Admin@123")
            };

            // Generate regular users
            for (int i = 0; i <= 10; i++)
            {
                var email = i == 0 ? "user@dlanguage.com" : $"user{i}@dlanguage.com";
                var createdDate = new DateTimeOffset(2024, 1 + (i % 12), 15, 0, 0, 0, TimeSpan.Zero);
                
                users.Add((new User
                {
                    UserName = email,
                    Email = email,
                    Name = userNames[i],
                    Role = UserRole.User,
                    IsActive = true,
                    EmailConfirmed = true,
                    CreatedAt = createdDate,
                    UpdatedAt = DateTimeOffset.UtcNow
                }, "User@123"));
            }

            foreach (var (user, password) in users)
            {
                var result = await userManager.CreateAsync(user, password);
                
                if (result.Succeeded)
                {
                    // Create cart for each user
                    var cart = new Cart
                    {
                        UserId = user.Id,
                        CreatedAt = user.CreatedAt,
                        UpdatedAt = user.CreatedAt
                    };
                    context.Carts.Add(cart);
                    
                    logger.LogInformation("User created: {Email} (ID: {Id}) with Cart", user.Email, user.Id);
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    logger.LogError("Failed to create user {Email}: {Errors}", user.Email, errors);
                }
            }
            // Simpan Carts setelah user dibuat
            await context.SaveChangesAsync();
        }

        private static async Task SeedInvoicesAsync(DlanguageDbContext context, ILogger logger)
        {
            if (context.Invoices.Any())
            {
                logger.LogInformation("Invoices already exist. Skipping invoice seed.");
                return;
            }

            logger.LogInformation("Seeding invoices...");

            var userIds = context.Users
                                 .Where(u => u.Role == UserRole.User)
                                 .OrderBy(u => u.CreatedAt)
                                 .Select(u => u.Id)
                                 .ToList();

            if (userIds.Count < 11)
            {
                logger.LogWarning("Not enough users found for invoice seeding. Expected 11, found {Count}", userIds.Count);
                return;
            }

            var invoicesToAdd = new List<Invoice>();
            var myCoursesToAdd = new List<MyCourse>();

            int invoiceCounter = 1;
            // Jadwal di AppDbContext.cs:
            // CourseId 1: Schedules 1-7
            // CourseId 2: Schedules 8-14
            // CourseId 3: Schedules 15-21
            // CourseId 4: Schedules 22-28
            // CourseId 5: Schedules 29-35
            // CourseId 6: Schedules 36-49
            // ======================================================================
            var invoiceData = new[]
            {
                // User (user@dlanguage.com) - userIds[0]
                (UserId: userIds[0], Year: 2024, Month: 2, Day: 15, PaymentMethodId: 1,
                    Courses: new[] { (CourseId: 1, ScheduleId: 1, Price: 400000m) }), // Dulu: 15
                
                (UserId: userIds[0], Year: 2024, Month: 5, Day: 20, PaymentMethodId: 2,
                    Courses: new[] { (CourseId: 3, ScheduleId: 15, Price: 200000m), (CourseId: 4, ScheduleId: 22, Price: 550000m) }), // Dulu: 89, 115
                
                (UserId: userIds[0], Year: 2024, Month: 9, Day: 10, PaymentMethodId: 3,
                    Courses: new[] { (CourseId: 6, ScheduleId: 36, Price: 450000m) }), // Dulu: 180

                // User Satu (user1@dlanguage.com) - userIds[1]
                (UserId: userIds[1], Year: 2024, Month: 3, Day: 5, PaymentMethodId: 4,
                    Courses: new[] { (CourseId: 2, ScheduleId: 8, Price: 2000000m) }), // Dulu: 30
                
                (UserId: userIds[1], Year: 2024, Month: 7, Day: 12, PaymentMethodId: 5,
                    Courses: new[] { (CourseId: 5, ScheduleId: 29, Price: 650000m) }), // Dulu: 145

                // User Dua (user2@dlanguage.com) - userIds[2]
                (UserId: userIds[2], Year: 2024, Month: 4, Day: 8, PaymentMethodId: 1,
                    Courses: new[] { (CourseId: 1, ScheduleId: 2, Price: 400000m), (CourseId: 3, ScheduleId: 16, Price: 200000m) }), // Dulu: 20, 92
                
                (UserId: userIds[2], Year: 2024, Month: 8, Day: 25, PaymentMethodId: 6,
                    Courses: new[] { (CourseId: 4, ScheduleId: 23, Price: 550000m) }), // Dulu: 125

                // User Tiga (user3@dlanguage.com) - userIds[3]
                (UserId: userIds[3], Year: 2024, Month: 5, Day: 15, PaymentMethodId: 2,
                    Courses: new[] { (CourseId: 2, ScheduleId: 9, Price: 2000000m) }), // Dulu: 35
                
                (UserId: userIds[3], Year: 2024, Month: 9, Day: 5, PaymentMethodId: 3,
                    Courses: new[] { (CourseId: 6, ScheduleId: 37, Price: 450000m), (CourseId: 1, ScheduleId: 3, Price: 400000m) }), // Dulu: 185, 25

                // User Empat (user4@dlanguage.com) - userIds[4]
                (UserId: userIds[4], Year: 2024, Month: 6, Day: 20, PaymentMethodId: 4,
                    Courses: new[] { (CourseId: 3, ScheduleId: 17, Price: 200000m) }), // Dulu: 95
                
                (UserId: userIds[4], Year: 2024, Month: 10, Day: 10, PaymentMethodId: 1,
                    Courses: new[] { (CourseId: 5, ScheduleId: 30, Price: 650000m), (CourseId: 4, ScheduleId: 24, Price: 550000m) }), // Dulu: 150, 130

                // User Lima (user5@dlanguage.com) - userIds[5]
                (UserId: userIds[5], Year: 2024, Month: 7, Day: 5, PaymentMethodId: 5,
                    Courses: new[] { (CourseId: 1, ScheduleId: 4, Price: 400000m) }), // Dulu: 18
                
                (UserId: userIds[5], Year: 2024, Month: 10, Day: 15, PaymentMethodId: 2,
                    Courses: new[] { (CourseId: 2, ScheduleId: 10, Price: 2000000m) }), // Dulu: 40

                // User Enam (user6@dlanguage.com) - userIds[6]
                (UserId: userIds[6], Year: 2024, Month: 8, Day: 10, PaymentMethodId: 6,
                    Courses: new[] { (CourseId: 6, ScheduleId: 38, Price: 450000m), (CourseId: 3, ScheduleId: 18, Price: 200000m) }), // Dulu: 190, 98

                // User Tujuh (user7@dlanguage.com) - userIds[7]
                (UserId: userIds[7], Year: 2024, Month: 9, Day: 20, PaymentMethodId: 3,
                    Courses: new[] { (CourseId: 4, ScheduleId: 25, Price: 550000m) }), // Dulu: 135
                
                (UserId: userIds[7], Year: 2024, Month: 10, Day: 5, PaymentMethodId: 4,
                    Courses: new[] { (CourseId: 5, ScheduleId: 31, Price: 650000m) }), // Dulu: 155

                // User Delapan (user8@dlanguage.com) - userIds[8]
                (UserId: userIds[8], Year: 2024, Month: 10, Day: 1, PaymentMethodId: 1,
                    Courses: new[] { (CourseId: 1, ScheduleId: 5, Price: 400000m), (CourseId: 2, ScheduleId: 11, Price: 2000000m) }), // Dulu: 22, 45

                // User Sembilan (user9@dlanguage.com) - userIds[9]
                (UserId: userIds[9], Year: 2024, Month: 10, Day: 12, PaymentMethodId: 5,
                    Courses: new[] { (CourseId: 3, ScheduleId: 19, Price: 200000m), (CourseId: 6, ScheduleId: 39, Price: 450000m) }), // Dulu: 100, 195

                // User Sepuluh (user10@dlanguage.com) - userIds[10]
                (UserId: userIds[10], Year: 2024, Month: 10, Day: 18, PaymentMethodId: 2,
                    Courses: new[] { (CourseId: 4, ScheduleId: 26, Price: 550000m), (CourseId: 5, ScheduleId: 32, Price: 650000m) }) // Dulu: 140, 160
            };


            foreach (var data in invoiceData)
            {
                var paidAt = new DateTimeOffset(data.Year, data.Month, data.Day, 10, 30, 0, TimeSpan.Zero);
                decimal totalAmount = data.Courses.Sum(c => c.Price);
                var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmss");
                var random = new Random().Next(1000, 9999);

                var invoice = new Invoice
                {
                    NumberInvoice = $"DLA-{timestamp}-{random}",
                    UserId = data.UserId,
                    PaymentMethodId = data.PaymentMethodId,
                    TotalAmount = totalAmount,
                    PaidAt = paidAt,
                    CreatedAt = paidAt,
                    UpdatedAt = paidAt
                };

                foreach (var course in data.Courses)
                {
                    var invoiceItem = new InvoiceItem
                    {
                        Invoice = invoice,
                        CourseId = course.CourseId,
                        ScheduleId = course.ScheduleId,
                        Price = course.Price,
                        CreatedAt = paidAt,
                        UpdatedAt = paidAt
                    };

                    invoice.Items.Add(invoiceItem);

                    myCoursesToAdd.Add(new MyCourse
                    {
                        UserId = data.UserId,
                        CourseId = course.CourseId,
                        ScheduleId = course.ScheduleId,
                        CreatedAt = paidAt,
                        UpdatedAt = paidAt
                    });
                }

                invoicesToAdd.Add(invoice);
                invoiceCounter++;
            }


            context.Invoices.AddRange(invoicesToAdd);
            context.MyCourses.AddRange(myCoursesToAdd);

            await context.SaveChangesAsync();

            logger.LogInformation("Seeded {InvoiceCount} invoices with {ItemCount} items and {CourseCount} my courses",
                invoicesToAdd.Count,
                invoicesToAdd.SelectMany(i => i.Items).Count(),
                myCoursesToAdd.Count);
        }
    
        private static async Task SeedCoursesAsync(DlanguageDbContext context, ILogger logger)
        {
            if (context.Courses.Any())
            {
                logger.LogInformation("Courses already exist. Skipping course seed.");
                return;
            }

            logger.LogInformation("Seeding courses...");

            var now = new DateTime(2025, 10, 25);
            var rand = new Random(12345);

            var categories = new[]
            {
                new { Id = 1, Title = "Arabic", ImagePrefix = "Arabic_Placeholder" },
                new { Id = 2, Title = "Deutsch", ImagePrefix = "Deutsch_Placeholder" },
                new { Id = 3, Title = "English", ImagePrefix = "English_Placeholder" },
                new { Id = 4, Title = "French", ImagePrefix = "French_Placeholder" },
                new { Id = 5, Title = "Indonesian", ImagePrefix = "Indonesian_Placeholder" },
                new { Id = 6, Title = "Japanesee", ImagePrefix = "Japanesee_Placeholder" },
                new { Id = 7, Title = "Mandarin", ImagePrefix = "Mandarin_Placeholder" },
                new { Id = 8, Title = "Melayu", ImagePrefix = "Melayu_Placeholder" }
            };

            var courses = new List<Course>();

            foreach (var cat in categories)
            {
                for (int i = 1; i <= 10; i++)
                {
                    string levelLabel = i <= 3 ? "Beginner" : i <= 6 ? "Intermediate" : i <= 9 ? "Advanced" : "Complete Package";
                    string title = i == 10 ? $"{cat.Title} {levelLabel} - Complete Package" : $"{cat.Title} {levelLabel} Course #{i}";
                    decimal price = levelLabel == "Beginner" ? NextPrice(rand, 100000, 500000)
                                : levelLabel == "Intermediate" ? NextPrice(rand, 500000, 1500000)
                                : levelLabel == "Advanced" ? NextPrice(rand, 1500000, 3000000)
                                : NextPrice(rand, 3000000, 5000000);
                    // string imageUrl = $"images/Class/{cat.ImagePrefix}-{i - 1}.png"; // uncomment jika file2 sudah tersedia
                    string imageUrl = $"images/Class/{cat.ImagePrefix}.png";
                    string description = BuildTwoParagraphDescription(cat.Title, levelLabel, title);
                    var createdAt = now.AddDays(-rand.Next(1, 400));
                    var updatedAt = createdAt.AddDays(rand.Next(0, 90));

                    courses.Add(new Course
                    {
                        CategoryId = cat.Id,
                        Title = title,
                        Description = description,
                        ImageUrl = imageUrl,
                        Price = price,
                        IsActive = true,
                        CreatedAt = createdAt,
                        UpdatedAt = updatedAt
                    });
                }
            }

            context.Courses.AddRange(courses);
            await context.SaveChangesAsync();

            logger.LogInformation("Seeded {CourseCount} courses", courses.Count);
        }

        private static decimal NextPrice(Random r, int min, int max)
        {
            int val = r.Next(min, max + 1);
            int rounded = (val / 1000) * 1000;
            return (decimal)rounded;
        }

        private static string BuildTwoParagraphDescription(string category, string level, string courseName)
        {
            var p1 = new[]
            {
                $"{courseName} adalah kursus {category} tingkat {level} yang dirancang untuk memberikan fondasi pembelajaran yang jelas dan terstruktur.",
                "Materi disusun secara bertahap sehingga peserta dapat memahami konsep dasar sebelum melanjutkan ke topik yang lebih kompleks.",
                "Setiap modul dilengkapi dengan latihan praktis yang fokus pada listening, speaking, reading, dan writing agar kemampuan berkembang seimbang.",
                "Instruktur memberikan umpan balik langsung dan contoh penggunaan nyata sehingga pembelajaran menjadi relevan dan mudah diterapkan."
            };

            var p2 = new[]
            {
                "Setelah menyelesaikan kursus ini peserta akan mampu menggunakan kosakata dan struktur kalimat yang relevan untuk levelnya dengan lebih percaya diri.",
                "Peserta akan mendapatkan strategi belajar mandiri dan sumber materi tambahan yang mendukung kelanjutan pembelajaran di luar kelas.",
                "Evaluasi berkala dan tugas proyek membantu mengukur kemajuan secara objektif sehingga peserta dan pengajar dapat menyesuaikan fokus belajar.",
                "Kursus ini cocok untuk mereka yang ingin mengembangkan kemampuan bahasa untuk tujuan studi, karier, atau pengalaman lintas budaya."
            };

            return string.Join(" ", p1) + "\n\n" + string.Join(" ", p2);
        }

        private static async Task SeedSchedulesAsync(DlanguageDbContext context, ILogger logger)
        {
            if (context.Schedules.Any())
            {
                logger.LogInformation("Schedules already exist. Skipping schedule seed.");
                return;
            }

            logger.LogInformation("Seeding schedules...");

            var schedules = new List<Schedule>();

            // Ambil semua course yang sudah ada
            var courses = context.Courses.ToList();

            foreach (var course in courses)
            {
                // 7 jadwal di bulan Juli 2025
                for (int day = 1; day <= 7; day++)
                {
                    schedules.Add(new Schedule
                    {
                        CourseId = course.Id,
                        ScheduleAt = new DateTime(2025, 7, day, 4, 0, 0, DateTimeKind.Utc),
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }

                // 7 jadwal di bulan Desember 2025
                for (int day = 1; day <= 7; day++)
                {
                    schedules.Add(new Schedule
                    {
                        CourseId = course.Id,
                        ScheduleAt = new DateTime(2025, 12, day, 4, 0, 0, DateTimeKind.Utc),
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
            }

            context.Schedules.AddRange(schedules);
            await context.SaveChangesAsync();

            logger.LogInformation("Seeded {ScheduleCount} schedules for {CourseCount} courses",
                schedules.Count, courses.Count);
        }
    }
}