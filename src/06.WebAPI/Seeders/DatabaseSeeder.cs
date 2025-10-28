using Microsoft.AspNetCore.Identity;
using MyApp.Infrastructure.Data;
using MyApp.Domain.Entities;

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

                // Seed Categories
                await SeedCategoriesAsync(context, logger);

                // Seed Courses
                await SeedCoursesAsync(context, logger);

                // Seed Schedules
                await SeedSchedulesAsync(context, logger);

                // Seed PaymentMethod
                await SeedPaymentMethodsAsync(context, logger);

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

            var coursesToUse = new List<Course>();
            var schedulesToUse = new Dictionary<int, Schedule>();

            for (int categoryId = 1; categoryId <= 6; categoryId++)
            {
                // Ambil course pertama di kategori ini
                var course = context.Courses
                    .OrderBy(c => c.Id)
                    .FirstOrDefault(c => c.CategoryId == categoryId);

                if (course != null)
                {
                    coursesToUse.Add(course);

                    // Ambil schedule pertama untuk course ini
                    var schedule = context.Schedules
                        .OrderBy(s => s.Id)
                        .FirstOrDefault(s => s.CourseId == course.Id);

                    if (schedule != null)
                    {
                        // Simpan schedule berdasarkan CourseId
                        schedulesToUse[course.Id] = schedule;
                    }
                    else
                    {
                        logger.LogWarning("No schedule found for CourseId {CourseId} (Category {CategoryId})", course.Id, categoryId);
                    }
                }
                else
                {
                    logger.LogWarning("No course found for CategoryId {CategoryId}", categoryId);
                }
            }

            if (coursesToUse.Count < 6 || schedulesToUse.Count < 6)
            {
                logger.LogError("Not enough unique courses/schedules found from categories 1-6 to seed invoices. Aborting.");
                return;
            }

            //    course1: Arabic (Id=1), course2: Deutsch (Id=11), course3: English (Id=21), etc.
            var c1 = coursesToUse[0]; // Arabic
            var c2 = coursesToUse[1]; // Deutsch
            var c3 = coursesToUse[2]; // English
            var c4 = coursesToUse[3]; // French
            var c5 = coursesToUse[4]; // Indonesian
            var c6 = coursesToUse[5]; // Japanese

            // Ambil schedule yang sesuai
            var s1 = schedulesToUse[c1.Id];
            var s2 = schedulesToUse[c2.Id];
            var s3 = schedulesToUse[c3.Id];
            var s4 = schedulesToUse[c4.Id];
            var s5 = schedulesToUse[c5.Id];
            var s6 = schedulesToUse[c6.Id];

            var invoiceData = new[]
            {
                // User (user@dlanguage.com) - userIds[0]
                (UserId: userIds[0], Year: 2024, Month: 2, Day: 15, PaymentMethodId: 1,
                    Courses: new[] { (CourseId: c1.Id, ScheduleId: s1.Id, Price: c1.Price) }), // Arabic
                
                (UserId: userIds[0], Year: 2024, Month: 5, Day: 20, PaymentMethodId: 2,
                    Courses: new[] { (CourseId: c3.Id, ScheduleId: s3.Id, Price: c3.Price), (CourseId: c4.Id, ScheduleId: s4.Id, Price: c4.Price) }), // English + French
                
                (UserId: userIds[0], Year: 2024, Month: 9, Day: 10, PaymentMethodId: 3,
                    Courses: new[] { (CourseId: c6.Id, ScheduleId: s6.Id, Price: c6.Price) }), // Japanese

                // User Satu (user1@dlanguage.com) - userIds[1]
                (UserId: userIds[1], Year: 2024, Month: 3, Day: 5, PaymentMethodId: 4,
                    Courses: new[] { (CourseId: c2.Id, ScheduleId: s2.Id, Price: c2.Price) }), // Deutsch
                
                (UserId: userIds[1], Year: 2024, Month: 7, Day: 12, PaymentMethodId: 5,
                    Courses: new[] { (CourseId: c5.Id, ScheduleId: s5.Id, Price: c5.Price) }), // Indonesian

                // User Dua (user2@dlanguage.com) - userIds[2]
                (UserId: userIds[2], Year: 2024, Month: 4, Day: 8, PaymentMethodId: 1,
                    Courses: new[] { (CourseId: c1.Id, ScheduleId: s1.Id, Price: c1.Price), (CourseId: c3.Id, ScheduleId: s3.Id, Price: c3.Price) }), // Arabic + English
                
                (UserId: userIds[2], Year: 2024, Month: 8, Day: 25, PaymentMethodId: 6,
                    Courses: new[] { (CourseId: c4.Id, ScheduleId: s4.Id, Price: c4.Price) }), // French

                // User Tiga (user3@dlanguage.com) - userIds[3]
                (UserId: userIds[3], Year: 2024, Month: 5, Day: 15, PaymentMethodId: 2,
                    Courses: new[] { (CourseId: c2.Id, ScheduleId: s2.Id, Price: c2.Price) }), // Deutsch
                
                (UserId: userIds[3], Year: 2024, Month: 9, Day: 5, PaymentMethodId: 3,
                    Courses: new[] { (CourseId: c6.Id, ScheduleId: s6.Id, Price: c6.Price), (CourseId: c1.Id, ScheduleId: s1.Id, Price: c1.Price) }), // Japanese + Arabic

                // User Empat (user4@dlanguage.com) - userIds[4]
                (UserId: userIds[4], Year: 2024, Month: 6, Day: 20, PaymentMethodId: 4,
                    Courses: new[] { (CourseId: c3.Id, ScheduleId: s3.Id, Price: c3.Price) }), // English
                
                (UserId: userIds[4], Year: 2024, Month: 10, Day: 10, PaymentMethodId: 1,
                    Courses: new[] { (CourseId: c5.Id, ScheduleId: s5.Id, Price: c5.Price), (CourseId: c4.Id, ScheduleId: s4.Id, Price: c4.Price) }), // Indonesian + French

                // User Lima (user5@dlanguage.com) - userIds[5]
                (UserId: userIds[5], Year: 2024, Month: 7, Day: 5, PaymentMethodId: 5,
                    Courses: new[] { (CourseId: c1.Id, ScheduleId: s1.Id, Price: c1.Price) }), // Arabic
                
                (UserId: userIds[5], Year: 2024, Month: 10, Day: 15, PaymentMethodId: 2,
                    Courses: new[] { (CourseId: c2.Id, ScheduleId: s2.Id, Price: c2.Price) }), // Deutsch

                // User Enam (user6@dlanguage.com) - userIds[6]
                (UserId: userIds[6], Year: 2024, Month: 8, Day: 10, PaymentMethodId: 6,
                    Courses: new[] { (CourseId: c6.Id, ScheduleId: s6.Id, Price: c6.Price), (CourseId: c3.Id, ScheduleId: s3.Id, Price: c3.Price) }), // Japanese + English

                // User Tujuh (user7@dlanguage.com) - userIds[7]
                (UserId: userIds[7], Year: 2024, Month: 9, Day: 20, PaymentMethodId: 3,
                    Courses: new[] { (CourseId: c4.Id, ScheduleId: s4.Id, Price: c4.Price) }), // French
                
                (UserId: userIds[7], Year: 2024, Month: 10, Day: 5, PaymentMethodId: 4,
                    Courses: new[] { (CourseId: c5.Id, ScheduleId: s5.Id, Price: c5.Price) }), // Indonesian

                // User Delapan (user8@dlanguage.com) - userIds[8]
                (UserId: userIds[8], Year: 2024, Month: 10, Day: 1, PaymentMethodId: 1,
                    Courses: new[] { (CourseId: c1.Id, ScheduleId: s1.Id, Price: c1.Price), (CourseId: c2.Id, ScheduleId: s2.Id, Price: c2.Price) }), // Arabic + Deutsch

                // User Sembilan (user9@dlanguage.com) - userIds[9]
                (UserId: userIds[9], Year: 2024, Month: 10, Day: 12, PaymentMethodId: 5,
                    Courses: new[] { (CourseId: c3.Id, ScheduleId: s3.Id, Price: c3.Price), (CourseId: c6.Id, ScheduleId: s6.Id, Price: c6.Price) }), // English + Japanese

                // User Sepuluh (user10@dlanguage.com) - userIds[10]
                (UserId: userIds[10], Year: 2024, Month: 10, Day: 18, PaymentMethodId: 2,
                    Courses: new[] { (CourseId: c4.Id, ScheduleId: s4.Id, Price: c4.Price), (CourseId: c5.Id, ScheduleId: s5.Id, Price: c5.Price) }) // French + Indonesian
            };

            var invoicesToAdd = new List<Invoice>();
            var myCoursesToAdd = new List<MyCourse>();
            var random = new Random();

            foreach (var data in invoiceData)
            {
                var paidAt = new DateTimeOffset(data.Year, data.Month, data.Day, 10, 30, 0, TimeSpan.Zero);
                decimal totalAmount = data.Courses.Sum(c => c.Price);
                var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmss");
                var randomSuffix = random.Next(1000, 9999);

                var invoice = new Invoice
                {
                    NumberInvoice = $"DLA-{timestamp}-{randomSuffix}",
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
            }

            context.Invoices.AddRange(invoicesToAdd);
            context.MyCourses.AddRange(myCoursesToAdd);

            await context.SaveChangesAsync();

            logger.LogInformation("Seeded {InvoiceCount} invoices with {ItemCount} items and {CourseCount} my courses",
                invoicesToAdd.Count,
                invoicesToAdd.SelectMany(i => i.Items).Count(),
                myCoursesToAdd.Count);
        }

        private static async Task SeedCategoriesAsync(DlanguageDbContext context, ILogger logger)
        {
            if (context.Categories.Any())
            {
                logger.LogInformation("Categories already exist. Skipping category seed.");
                return;
            }

            logger.LogInformation("Seeding categories...");

            var categories = new List<Category>
            {
                new Category
                {
                    Title = "Arabic",
                    Description = "Bahasa Arab adalah bahasa Semitik yang menjadi bahasa utama di Timur Tengah dan Afrika Utara, ditulis dengan huruf Arab yang khas dan memiliki sejarah sastra yang sangat kaya, mulai dari puisi pra-Islam hingga Al-Qur’an yang menjadi tonggak peradaban Islam. Mempelajari bahasa Arab memberi kelebihan besar, baik untuk memahami teks-teks klasik maupun untuk membuka peluang bisnis dan diplomasi di kawasan yang kaya sumber daya. Bahasa ini menjadi bahasa nasional di lebih dari 20 negara, termasuk Arab Saudi, Mesir, Uni Emirat Arab, dan Maroko. Di era globalisasi, mempelajari bahasa Arab penting karena kawasan Timur Tengah semakin berperan dalam ekonomi, energi, dan politik dunia. Fakta uniknya, bahasa Arab memiliki lebih dari 12 juta kata, menjadikannya salah satu bahasa dengan kosakata terkaya di dunia.",
                    ImageUrl = "images/Flags/Arab.png",
                    ImageHeroUrl = "images/HeroClass/Arabic.png",
                    IsActive = true
                },
                new Category
                {
                    Title = "Deutsch",
                    Description = "Bahasa Jerman adalah bahasa Indo-Eropa yang digunakan luas di Eropa Tengah, dikenal dengan struktur tata bahasa yang logis dan presisi tinggi, sehingga sering dianggap sebagai bahasa ilmu pengetahuan, filsafat, dan teknik. Kelebihan mempelajari bahasa Jerman adalah akses langsung ke literatur klasik, karya ilmiah, serta peluang studi dan kerja di negara-negara maju. Bahasa ini menjadi bahasa nasional di Jerman, Austria, Swiss, dan Liechtenstein. Saat ini, bahasa Jerman penting dipelajari karena Jerman adalah salah satu motor ekonomi Uni Eropa dan pusat inovasi teknologi. Fakta uniknya, bahasa Jerman memiliki kata-kata majemuk yang sangat panjang, seperti Donaudampfschifffahrtsgesellschaftskapitän, yang menunjukkan kekayaan ekspresinya.",
                    ImageUrl = "images/Flags/deutsch.png",
                    ImageHeroUrl = "images/HeroClass/Deutsch.png",
                    IsActive = true
                },
                new Category
                {
                    Title = "English",
                    Description = "Bahasa Inggris adalah bahasa Jermanik yang berkembang di Inggris dan kini menjadi lingua franca global, digunakan dalam bisnis, teknologi, pendidikan, hingga hiburan. Kelebihan mempelajari bahasa Inggris adalah kemampuannya membuka akses ke informasi internasional, peluang karier global, serta komunikasi lintas budaya. Bahasa ini menjadi bahasa nasional di Inggris, Amerika Serikat, Australia, Kanada, dan banyak negara lain. Di era digital, bahasa Inggris semakin penting karena mayoritas konten internet, penelitian, dan inovasi teknologi ditulis dalam bahasa ini. Fakta uniknya, meskipun kosakatanya sangat luas, tata bahasa Inggris relatif sederhana dibandingkan banyak bahasa lain, sehingga cepat dipelajari oleh pemula.",
                    ImageUrl = "images/Flags/english.png",
                    ImageHeroUrl = "images/HeroClass/English.png",
                    IsActive = true
                },
                new Category
                {
                    Title = "French",
                    Description = "Bahasa Prancis adalah bahasa Romawi yang dikenal sebagai bahasa diplomasi, seni, dan budaya, dengan sejarah panjang dalam sastra, filsafat, dan politik dunia. Mempelajari bahasa Prancis memberi kelebihan berupa akses ke karya sastra klasik, peluang studi di universitas ternama, serta jaringan internasional di negara-negara berbahasa Prancis. Bahasa ini menjadi bahasa nasional di Prancis, Belgia, Swiss, Kanada (Quebec), dan lebih dari 20 negara Afrika. Saat ini, bahasa Prancis penting karena merupakan salah satu bahasa resmi PBB, Uni Eropa, dan organisasi internasional lainnya. Fakta uniknya, bahasa Prancis pernah menjadi bahasa resmi diplomasi dunia sebelum digantikan oleh bahasa Inggris.",
                    ImageUrl = "images/Flags/french.png",
                    ImageHeroUrl = "images/HeroClass/French.png",
                    IsActive = true
                },
                new Category
                {
                    Title = "Indonesian",
                    Description = "Bahasa Indonesia adalah bahasa Austronesia yang menjadi bahasa persatuan di Indonesia, negara kepulauan terbesar di dunia dengan lebih dari 270 juta penduduk. Kelebihan mempelajari bahasa Indonesia adalah kemudahan tata bahasanya yang sederhana tanpa konjugasi kata kerja, serta peluang besar untuk memahami budaya Nusantara yang kaya. Bahasa ini menjadi bahasa nasional di Indonesia dan dipahami oleh hampir seluruh masyarakatnya meskipun terdapat ratusan bahasa daerah. Saat ini, bahasa Indonesia semakin penting karena Indonesia tumbuh sebagai kekuatan ekonomi Asia Tenggara. Fakta uniknya, bahasa Indonesia menggunakan banyak serapan dari bahasa Sanskerta, Arab, Belanda, hingga Inggris, menjadikannya bahasa yang dinamis dan modern.",
                    ImageUrl = "images/Flags/Indonesia.png",
                    ImageHeroUrl = "images/HeroClass/Indonesian.png",
                    IsActive = true
                },
                new Category
                {
                    Title = "Japanesee",
                    Description = "Bahasa Jepang adalah bahasa unik yang digunakan di Jepang, dengan sistem penulisan yang kompleks menggabungkan kanji (aksara Tionghoa) dan kana (hiragana serta katakana). Kelebihan mempelajari bahasa Jepang adalah akses langsung ke budaya populer seperti anime, manga, dan musik, sekaligus peluang kerja di salah satu negara dengan teknologi paling maju di dunia. Bahasa ini menjadi bahasa nasional di Jepang dan digunakan oleh lebih dari 125 juta orang. Saat ini, bahasa Jepang penting karena Jepang tetap menjadi pusat inovasi, budaya, dan ekonomi global. Fakta uniknya, bahasa Jepang memiliki berbagai tingkat kesopanan (keigo) yang mencerminkan hierarki sosial dengan sangat detail.",
                    ImageUrl = "images/Flags/Japan.png",
                    ImageHeroUrl = "images/HeroClass/Japan.png",
                    IsActive = true
                },
                new Category
                {
                    Title = "Mandarin",
                    Description = "Bahasa Mandarin adalah bahasa Sino-Tibet yang menjadi bahasa dengan penutur terbanyak di dunia, digunakan oleh lebih dari satu miliar orang. Kelebihan mempelajari bahasa Mandarin adalah peluang besar dalam bisnis, teknologi, dan hubungan internasional, mengingat Tiongkok adalah salah satu kekuatan ekonomi terbesar dunia. Bahasa ini menjadi bahasa nasional di Tiongkok, Taiwan, dan salah satu bahasa resmi di Singapura. Saat ini, bahasa Mandarin sangat penting karena peran Tiongkok yang semakin dominan dalam perdagangan global. Fakta uniknya, bahasa Mandarin menggunakan sistem nada (empat nada utama) yang membuat arti kata bisa berubah total hanya berdasarkan intonasi.",
                    ImageUrl = "images/Flags/China.png",
                    ImageHeroUrl = "images/HeroClass/Mandarin.png",
                    IsActive = true
                },
                new Category
                {
                    Title = "Melayu",
                    Description = "Bahasa Melayu adalah bahasa Austronesia yang menjadi dasar bagi bahasa Indonesia dan digunakan luas di Asia Tenggara, dengan sejarah panjang sebagai bahasa perdagangan dan diplomasi di kawasan. Kelebihan mempelajari bahasa Melayu adalah kemudahan tata bahasanya yang sederhana serta peluang untuk berkomunikasi dengan masyarakat di Malaysia, Brunei, dan sebagian Singapura. Bahasa ini menjadi bahasa nasional di Malaysia dan Brunei Darussalam. Saat ini, bahasa Melayu penting karena Asia Tenggara semakin menjadi pusat pertumbuhan ekonomi dunia. Fakta uniknya, bahasa Melayu pernah menjadi lingua franca di jalur perdagangan maritim Asia Tenggara selama berabad-abad, bahkan sebelum era kolonial.",
                    ImageUrl = "images/Flags/Malasyia.png",
                    ImageHeroUrl = "images/HeroClass/Malasyia.png",
                    IsActive = true
                }
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            logger.LogInformation("Seeded {CategoryCount} categories", categories.Count);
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

        public static async Task SeedPaymentMethodsAsync(DlanguageDbContext context, ILogger logger)
        {
            if (context.PaymentMethods.Any())
            {
                logger.LogInformation("Payment methods already exist. Skipping payment method seed.");
                return;
            }

            logger.LogInformation("Seeding payment methods...");

            var paymentMethods = new List<PaymentMethod>
            {
                new PaymentMethod { Title = "Gopay",   ImageUrl = "images/Payments/Gopay.svg",   IsActive = true },
                new PaymentMethod { Title = "OVO",     ImageUrl = "images/Payments/OVO.svg",     IsActive = true },
                new PaymentMethod { Title = "DANA",    ImageUrl = "images/Payments/DANA.svg",    IsActive = true },
                new PaymentMethod { Title = "Mandiri", ImageUrl = "images/Payments/Mandiri.svg", IsActive = true },
                new PaymentMethod { Title = "BCA",     ImageUrl = "images/Payments/BCA.svg",     IsActive = true },
                new PaymentMethod { Title = "BNI",     ImageUrl = "images/Payments/BNI.svg",     IsActive = true }
            };

            await context.PaymentMethods.AddRangeAsync(paymentMethods);
            await context.SaveChangesAsync();

            logger.LogInformation("Seeded {PaymentMethodCount} payment methods", paymentMethods.Count);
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