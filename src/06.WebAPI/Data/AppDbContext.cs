
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Models;
using Microsoft.AspNetCore.Identity;

namespace MyApp.WebAPI.Data
{
    public class DlanguageDbContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public DlanguageDbContext(DbContextOptions<DlanguageDbContext> options) : base(options)
        {

        }

        // public DbSet<User> Users => Set<User>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Schedule> Schedules => Set<Schedule>();
        public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

        public DbSet<MyCourse> MyCourses => Set<MyCourse>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ========== ENTITY CONFIGURATIONS ==========
            ConfigureUser(modelBuilder);
            ConfigureCategory(modelBuilder);
            ConfigureCourse(modelBuilder);
            ConfigureSchedule(modelBuilder);
            ConfigurePaymentMethod(modelBuilder);
            ConfigureCart(modelBuilder);
            ConfigureCartItem(modelBuilder);
            ConfigureInvoice(modelBuilder);
            ConfigureInvoiceItem(modelBuilder);
            ConfigureMyCourse(modelBuilder);

            // ========== RENAME ENTITY FRAMEWORK TABLES ==========
            // modelBuilder.Entity<IdentityRole<int>>().ToTable("Roles");
            // modelBuilder.Entity<IdentityUserRole<int>>().ToTable("UserRoles");

            // ========== IGNORE UNUSED IDENTITY TABLES ==========
            // Tabel ini tidak akan dibuat di database
            modelBuilder.Ignore<IdentityRole<int>>();
            modelBuilder.Ignore<IdentityUserRole<int>>();
            modelBuilder.Ignore<IdentityUserClaim<int>>();
            modelBuilder.Ignore<IdentityUserLogin<int>>();
            modelBuilder.Ignore<IdentityUserToken<int>>();
            modelBuilder.Ignore<IdentityRoleClaim<int>>();
            
            // ========== GLOBAL CONFIGURATIONS ==========
            ApplyGlobalConfigurations(modelBuilder);

            // ========== DATA SEEDING ==========
            // Seed initial data untuk development dan testing
            SeedData(modelBuilder);
        }

        private void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                // entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                      .IsRequired()
                      .HasMaxLength(100)
                      .HasComment("Full name");
                entity.Property(e => e.Email)
                      .IsRequired()
                      .HasMaxLength(150)
                      .HasComment("Unique email address");
                entity.HasIndex(e => e.Email)
                      .IsUnique()
                      .HasDatabaseName("UX_Users_Email");
                // entity.Property(e => e.Password)
                //       .IsRequired()
                //       .HasMaxLength(500)
                //       .HasComment("User password");
                entity.Property(e => e.RefreshToken)
                      .HasMaxLength(500);
                entity.Property(e => e.IsActive)
                      .IsRequired()
                      .HasComment("1=Active, 0=Inactive");
                entity.Property(e => e.Role)
                      .IsRequired()
                      .HasComment("0=User, 1=Admin");
            });
        }
        private void ConfigureCategory(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(120)
                      .HasComment("Category title");
                entity.Property(e => e.ImageUrl)
                      .IsRequired()
                      .HasMaxLength(255)
                      .HasComment("Category image URL");
                entity.Property(e => e.ImageHeroUrl)
                      .IsRequired()
                      .HasMaxLength(255)
                      .HasComment("Category hero image URL");
                entity.Property(e => e.Description)
                      .IsRequired()
                      .HasMaxLength(1000)
                      .HasComment("Category description");
                entity.Property(e => e.IsActive)
                      .IsRequired()
                      .HasDefaultValue(true)
                      .HasComment("Soft delete flag");
                entity.HasIndex(e => e.Title)
                      .IsUnique()
                      .HasDatabaseName("UX_Categories_Title");
            });
        }
        private void ConfigureCourse(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>(entity =>
            {
                entity.ToTable("Courses");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(150)
                      .HasComment("Course title");
                entity.Property(e => e.Description)
                      .IsRequired()
                      .HasMaxLength(10000)
                      .HasComment("Course description");
                entity.Property(e => e.ImageUrl)
                      .IsRequired()
                      .HasMaxLength(255)
                      .HasComment("Course image URL");
                entity.Property(e => e.Price)
                      .IsRequired()
                      .HasColumnType("decimal(18,2)")
                      .HasComment("Course price");
                entity.Property(e => e.CategoryId)
                      .IsRequired()
                      .HasComment("Foreign key to Category Id");

                entity.HasOne(e => e.Category)
                      .WithMany(c => c.Courses)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_Courses_Categories");

                entity.HasIndex(e => e.Title)
                      .IsUnique()
                      .HasDatabaseName("UX_Courses_Title");
            });
        }
        private void ConfigureSchedule(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Schedule>(entity =>
            {
                entity.ToTable("Schedules");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.CourseId)
                      .IsRequired()
                      .HasComment("Foreign key to Course Id");
                entity.Property(e => e.ScheduleAt)
                      .IsRequired()
                      .HasComment("Scheduled date and time");

                entity.HasOne(e => e.Course)
                      .WithMany(c => c.Schedules)
                      .HasForeignKey(e => e.CourseId)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("FK_Schedules_Courses");

                entity.HasIndex(e => new { e.CourseId, e.ScheduleAt })
                      .IsUnique()
                      .HasDatabaseName("UX_Schedules_CourseId_ScheduleAt");
            });
        }

        private void ConfigureCart(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.ToTable("Cart");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.UserId)
                    .IsRequired(); // pastikan FK tidak nullable jika one-to-one wajib

                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();

                entity.HasOne(c => c.User)
                    .WithOne(u => u.Cart) // pastikan User.Cart adalah singular
                    .HasForeignKey<Cart>(c => c.UserId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Cart_User");

                entity.HasIndex(e => e.UserId)
                    .IsUnique() // enforce one-to-one
                    .HasDatabaseName("UX_UserId");
            });
        }

        private void ConfigureCartItem(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.ToTable("CartItems");
                entity.HasKey(e => e.Id);

                entity.HasOne(ci => ci.Cart)
                    .WithMany(c => c.CartItems)
                    .HasForeignKey(ci => ci.CartId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ci => ci.Course)
                    .WithMany(c => c.CartItems)
                    .HasForeignKey(ci => ci.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ci => ci.Schedule)
                    .WithMany(s => s.CartItems)
                    .HasForeignKey(ci => ci.ScheduleId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => new { e.CartId, e.CourseId, e.ScheduleId })
                    .IsUnique()
                    .HasDatabaseName("UX_CartItem_Cart_Course_Schedule");
            });
        }


        private void ConfigureMyCourse(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MyCourse>(entity =>
            {
                entity.ToTable("MyCourses");
                entity.HasKey(e => e.Id);

                entity.HasOne(m => m.Schedule)
                      .WithMany(s => s.MyCourses) 
                      .HasForeignKey(m => m.ScheduleId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_MyCourse_Schedules_ScheduleId");

                entity.HasOne(m => m.Course)
                      .WithMany(c => c.MyCourses)
                      .HasForeignKey(m => m.CourseId)
                      .OnDelete(DeleteBehavior.Restrict) 
                      .HasConstraintName("FK_MyCourse_Courses_CourseId"); 

                entity.HasOne(m => m.User)
                      .WithMany(u => u.MyCourses) 
                      .HasForeignKey(m => m.UserId)
                      .OnDelete(DeleteBehavior.Cascade) 
                      .HasConstraintName("FK_MyCourse_Users_UserId");

                entity.HasIndex(e => new { e.UserId, e.CourseId, e.ScheduleId })
                      .IsUnique()
                      .HasDatabaseName("UX_MyCourse_User_Course_Schedule");
            });
        }
        private void ConfigurePaymentMethod(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PaymentMethod>(entity =>
            {
                entity.ToTable("PaymentMethods");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(100)
                      .HasComment("Payment method title");
                entity.Property(e => e.ImageUrl)
                      .IsRequired()
                      .HasMaxLength(255)
                      .HasComment("Payment method image URL");

                entity.Property(e => e.IsActive)
                      .IsRequired()
                      .HasComment("Payment method status");

                entity.HasIndex(e => e.Title)
                      .IsUnique()
                      .HasDatabaseName("UX_PaymentMethods_Title");
            });
        }

        private void ConfigureInvoice(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.ToTable("Invoices");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.NumberInvoice)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(e => e.TotalAmount)
                      .HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Invoices)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.PaymentMethod)
                      .WithMany(pm => pm.Invoices)
                      .HasForeignKey(e => e.PaymentMethodId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigureInvoiceItem(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InvoiceItem>(entity =>
            {
                entity.ToTable("InvoiceItems");
                entity.HasKey(e => e.Id);

                entity.HasOne(ii => ii.Invoice)
                      .WithMany(i => i.Items)
                      .HasForeignKey(ii => ii.InvoiceId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ii => ii.Course)
                      .WithMany(c => c.InvoiceItems)
                      .HasForeignKey(ii => ii.CourseId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(ii => ii.Schedule)
                      .WithMany(s => s.InvoiceItems)
                      .HasForeignKey(ii => ii.ScheduleId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.Property(e => e.Price)
                      .IsRequired()
                      .HasColumnType("decimal(18,2)")
                      .HasComment("Price at the time of purchase");
            });
        }

        private void ApplyGlobalConfigurations(ModelBuilder modelBuilder)
        {
            // ========== GLOBAL NAMING CONVENTIONS ==========

            // Configure semua string properties untuk use NVARCHAR instead of NVARCHAR(MAX)
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    // Set default max length untuk string properties yang belum dikonfigurasi
                    if (property.ClrType == typeof(string) && property.GetMaxLength() == null)
                    {
                        property.SetMaxLength(255); // Default max length
                    }

                    // Configure decimal properties untuk consistent precision
                    if (property.ClrType == typeof(decimal) || property.ClrType == typeof(decimal?))
                    {
                        if (property.GetColumnType() == null)
                        {
                            property.SetColumnType("decimal(18,2)"); // Default decimal precision
                        }
                    }
                }
            }

            // ========== GLOBAL QUERY FILTERS ==========
            // Apply soft delete filter globally (if needed in future)
            // modelBuilder.Entity<Product>().HasQueryFilter(p => p.IsActive);
            // modelBuilder.Entity<Category>().HasQueryFilter(c => c.IsActive);
        }

        private void SeedData(ModelBuilder mb)
        {
            // mb.Entity<User>().HasData(
            //     new User { Id = 1, Name = "Admin", Email = "admin@email.com", Password = "admin123", Role = UserRole.User, IsActive = true },
            //     new User { Id = 2, Name = "Agung", Email = "Agung@dlanguage.com", Password = "user123", Role = UserRole.User, IsActive = true },
            //     new User { Id = 3, Name = "Bachtiar", Email = "Bachtiar@dlanguage.com", Password = "user123", Role = UserRole.User, IsActive = true },
            //     new User { Id = 4, Name = "Yasir", Email = "Yasir@dlanguage.com", Password = "user123", Role = UserRole.User, IsActive = true },
            //     new User { Id = 5, Name = "Sotong", Email = "Sotong@dlanguage.com", Password = "user123", Role = UserRole.User, IsActive = true },
            //     new User { Id = 6, Name = "Rendang", Email = "Rendang@dlanguage.com", Password = "user123", Role = UserRole.User, IsActive = true },
            //     new User { Id = 7, Name = "Pecel", Email = "Pecel@dlanguage.com", Password = "user123", Role = UserRole.User, IsActive = true }
            // );


            mb.Entity<Category>().HasData(
                new Category
                {
                    Id = 1,
                    Title = "Arabic",
                    Description = "Bahasa Arab adalah bahasa Semitik yang menjadi bahasa utama di Timur Tengah dan Afrika Utara, ditulis dengan huruf Arab yang khas dan memiliki sejarah sastra yang sangat kaya, mulai dari puisi pra-Islam hingga Al-Qur’an yang menjadi tonggak peradaban Islam. Mempelajari bahasa Arab memberi kelebihan besar, baik untuk memahami teks-teks klasik maupun untuk membuka peluang bisnis dan diplomasi di kawasan yang kaya sumber daya. Bahasa ini menjadi bahasa nasional di lebih dari 20 negara, termasuk Arab Saudi, Mesir, Uni Emirat Arab, dan Maroko. Di era globalisasi, mempelajari bahasa Arab penting karena kawasan Timur Tengah semakin berperan dalam ekonomi, energi, dan politik dunia. Fakta uniknya, bahasa Arab memiliki lebih dari 12 juta kata, menjadikannya salah satu bahasa dengan kosakata terkaya di dunia.",
                    ImageUrl = "images/Flags/Arab.svg",
                    ImageHeroUrl = "images/HeroClass/Arabic.png",
                    IsActive = true
                },
                new Category
                {
                    Id = 2,
                    Title = "Deutsch",
                    Description = "Bahasa Jerman adalah bahasa Indo-Eropa yang digunakan luas di Eropa Tengah, dikenal dengan struktur tata bahasa yang logis dan presisi tinggi, sehingga sering dianggap sebagai bahasa ilmu pengetahuan, filsafat, dan teknik. Kelebihan mempelajari bahasa Jerman adalah akses langsung ke literatur klasik, karya ilmiah, serta peluang studi dan kerja di negara-negara maju. Bahasa ini menjadi bahasa nasional di Jerman, Austria, Swiss, dan Liechtenstein. Saat ini, bahasa Jerman penting dipelajari karena Jerman adalah salah satu motor ekonomi Uni Eropa dan pusat inovasi teknologi. Fakta uniknya, bahasa Jerman memiliki kata-kata majemuk yang sangat panjang, seperti Donaudampfschifffahrtsgesellschaftskapitän, yang menunjukkan kekayaan ekspresinya.",
                    ImageUrl = "images/Flags/deutsch.svg",
                    ImageHeroUrl = "images/HeroClass/Deutsch.png",
                    IsActive = true
                },
                new Category
                {
                    Id = 3,
                    Title = "English",
                    Description = "Bahasa Inggris adalah bahasa Jermanik yang berkembang di Inggris dan kini menjadi lingua franca global, digunakan dalam bisnis, teknologi, pendidikan, hingga hiburan. Kelebihan mempelajari bahasa Inggris adalah kemampuannya membuka akses ke informasi internasional, peluang karier global, serta komunikasi lintas budaya. Bahasa ini menjadi bahasa nasional di Inggris, Amerika Serikat, Australia, Kanada, dan banyak negara lain. Di era digital, bahasa Inggris semakin penting karena mayoritas konten internet, penelitian, dan inovasi teknologi ditulis dalam bahasa ini. Fakta uniknya, meskipun kosakatanya sangat luas, tata bahasa Inggris relatif sederhana dibandingkan banyak bahasa lain, sehingga cepat dipelajari oleh pemula.",
                    ImageUrl = "images/Flags/english.svg",
                    ImageHeroUrl = "images/HeroClass/English.png",
                    IsActive = true
                },
                new Category
                {
                    Id = 4,
                    Title = "French",
                    Description = "Bahasa Prancis adalah bahasa Romawi yang dikenal sebagai bahasa diplomasi, seni, dan budaya, dengan sejarah panjang dalam sastra, filsafat, dan politik dunia. Mempelajari bahasa Prancis memberi kelebihan berupa akses ke karya sastra klasik, peluang studi di universitas ternama, serta jaringan internasional di negara-negara berbahasa Prancis. Bahasa ini menjadi bahasa nasional di Prancis, Belgia, Swiss, Kanada (Quebec), dan lebih dari 20 negara Afrika. Saat ini, bahasa Prancis penting karena merupakan salah satu bahasa resmi PBB, Uni Eropa, dan organisasi internasional lainnya. Fakta uniknya, bahasa Prancis pernah menjadi bahasa resmi diplomasi dunia sebelum digantikan oleh bahasa Inggris.",
                    ImageUrl = "images/Flags/french.svg",
                    ImageHeroUrl = "images/HeroClass/French.png",
                    IsActive = true
                },
                new Category
                {
                    Id = 5,
                    Title = "Indonesian",
                    Description = "Bahasa Indonesia adalah bahasa Austronesia yang menjadi bahasa persatuan di Indonesia, negara kepulauan terbesar di dunia dengan lebih dari 270 juta penduduk. Kelebihan mempelajari bahasa Indonesia adalah kemudahan tata bahasanya yang sederhana tanpa konjugasi kata kerja, serta peluang besar untuk memahami budaya Nusantara yang kaya. Bahasa ini menjadi bahasa nasional di Indonesia dan dipahami oleh hampir seluruh masyarakatnya meskipun terdapat ratusan bahasa daerah. Saat ini, bahasa Indonesia semakin penting karena Indonesia tumbuh sebagai kekuatan ekonomi Asia Tenggara. Fakta uniknya, bahasa Indonesia menggunakan banyak serapan dari bahasa Sanskerta, Arab, Belanda, hingga Inggris, menjadikannya bahasa yang dinamis dan modern.",
                    ImageUrl = "images/Flags/Indonesia.svg",
                    ImageHeroUrl = "images/HeroClass/Indonesian.png",
                    IsActive = true
                },
                new Category
                {
                    Id = 6,
                    Title = "Japanesee",
                    Description = "Bahasa Jepang adalah bahasa unik yang digunakan di Jepang, dengan sistem penulisan yang kompleks menggabungkan kanji (aksara Tionghoa) dan kana (hiragana serta katakana). Kelebihan mempelajari bahasa Jepang adalah akses langsung ke budaya populer seperti anime, manga, dan musik, sekaligus peluang kerja di salah satu negara dengan teknologi paling maju di dunia. Bahasa ini menjadi bahasa nasional di Jepang dan digunakan oleh lebih dari 125 juta orang. Saat ini, bahasa Jepang penting karena Jepang tetap menjadi pusat inovasi, budaya, dan ekonomi global. Fakta uniknya, bahasa Jepang memiliki berbagai tingkat kesopanan (keigo) yang mencerminkan hierarki sosial dengan sangat detail.",
                    ImageUrl = "images/Flags/Japan.svg",
                    ImageHeroUrl = "images/HeroClass/Japan.png",
                    IsActive = true
                },
                new Category
                {
                    Id = 7,
                    Title = "Mandarin",
                    Description = "Bahasa Mandarin adalah bahasa Sino-Tibet yang menjadi bahasa dengan penutur terbanyak di dunia, digunakan oleh lebih dari satu miliar orang. Kelebihan mempelajari bahasa Mandarin adalah peluang besar dalam bisnis, teknologi, dan hubungan internasional, mengingat Tiongkok adalah salah satu kekuatan ekonomi terbesar dunia. Bahasa ini menjadi bahasa nasional di Tiongkok, Taiwan, dan salah satu bahasa resmi di Singapura. Saat ini, bahasa Mandarin sangat penting karena peran Tiongkok yang semakin dominan dalam perdagangan global. Fakta uniknya, bahasa Mandarin menggunakan sistem nada (empat nada utama) yang membuat arti kata bisa berubah total hanya berdasarkan intonasi.",
                    ImageUrl = "images/Flags/China.svg",
                    ImageHeroUrl = "images/HeroClass/Mandarin.png",
                    IsActive = true
                },
                new Category
                {
                    Id = 8,
                    Title = "Melayu",
                    Description = "Bahasa Melayu adalah bahasa Austronesia yang menjadi dasar bagi bahasa Indonesia dan digunakan luas di Asia Tenggara, dengan sejarah panjang sebagai bahasa perdagangan dan diplomasi di kawasan. Kelebihan mempelajari bahasa Melayu adalah kemudahan tata bahasanya yang sederhana serta peluang untuk berkomunikasi dengan masyarakat di Malaysia, Brunei, dan sebagian Singapura. Bahasa ini menjadi bahasa nasional di Malaysia dan Brunei Darussalam. Saat ini, bahasa Melayu penting karena Asia Tenggara semakin menjadi pusat pertumbuhan ekonomi dunia. Fakta uniknya, bahasa Melayu pernah menjadi lingua franca di jalur perdagangan maritim Asia Tenggara selama berabad-abad, bahkan sebelum era kolonial.",
                    ImageUrl = "images/Flags/Malasyia.svg",
                    ImageHeroUrl = "images/HeroClass/Malasyia.png",
                    IsActive = true
                }
            );

            // mb.Entity<Course>().HasData(
            //     new Course { Id = 1, Title = "Basic English for Junior", Description = "Deskripsi dari course ini : Course ini dimana anda bisa belajar bahasa dari 0 sampai mahir.", ImageUrl = "images/Class/English-Basic.svg", Price = 400000m, IsActive = true, CategoryId = 3 },
            //     new Course { Id = 2, Title = "Complit Package - Expert English, TOEFL and IELT", Description = "Deskripsi dari course ini : Course ini dimana anda bisa belajar bahasa dari 0 sampai mahir.", ImageUrl = "images/Class/English-Expert.svg", Price = 2000000m, IsActive = true, CategoryId = 3 },
            //     new Course { Id = 3, Title = "Level 1 Mandarin", Description = "Deskripsi dari course ini : Course ini dimana anda bisa belajar bahasa dari 0 sampai mahir.", ImageUrl = "images/Class/Mandarin-Level1.svg", Price = 200000, IsActive = true, CategoryId = 7 },
            //     new Course { Id = 4, Title = "Arabic Course s- Beginner to Middle", Description = "Deskripsi dari course ini : Course ini dimana anda bisa belajar bahasa dari 0 sampai mahir.", ImageUrl = "images/Class/Arabic-Beginner.svg", Price = 550000, IsActive = true, CategoryId = 1 },
            //     new Course { Id = 5, Title = "Kursus Bahasa Indonesia", Description = "Deskripsi dari course ini : Course ini dimana anda bisa belajar bahasa dari 0 sampai mahir.", ImageUrl = "images/Class/Indonesian.svg", Price = 650000, IsActive = true, CategoryId = 5 },
            //     new Course { Id = 6, Title = "Germany Language for Junior", Description = "Deskripsi dari course ini : Course ini dimana anda bisa belajar bahasa dari 0 sampai mahir.", ImageUrl = "images/Class/Germany-Junior.svg", Price = 450000, IsActive = true, CategoryId = 2 }
            // );
            GenerateCourseSeed(mb);

            mb.Entity<Schedule>().HasData(
                new Schedule { Id = 1, CourseId = 1, ScheduleAt = new DateTime(2025, 11, 10, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 2, CourseId = 1, ScheduleAt = new DateTime(2025, 11, 11, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 3, CourseId = 1, ScheduleAt = new DateTime(2025, 11, 12, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 4, CourseId = 1, ScheduleAt = new DateTime(2025, 11, 13, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 5, CourseId = 1, ScheduleAt = new DateTime(2025, 11, 14, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 6, CourseId = 1, ScheduleAt = new DateTime(2025, 11, 15, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 7, CourseId = 1, ScheduleAt = new DateTime(2025, 11, 16, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 8, CourseId = 2, ScheduleAt = new DateTime(2025, 11, 10, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 9, CourseId = 2, ScheduleAt = new DateTime(2025, 11, 11, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 10, CourseId = 2, ScheduleAt = new DateTime(2025, 11, 12, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 11, CourseId = 2, ScheduleAt = new DateTime(2025, 11, 13, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 12, CourseId = 2, ScheduleAt = new DateTime(2025, 11, 14, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 13, CourseId = 2, ScheduleAt = new DateTime(2025, 11, 15, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 14, CourseId = 2, ScheduleAt = new DateTime(2025, 11, 16, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 15, CourseId = 3, ScheduleAt = new DateTime(2025, 11, 10, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 16, CourseId = 3, ScheduleAt = new DateTime(2025, 11, 11, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 17, CourseId = 3, ScheduleAt = new DateTime(2025, 11, 12, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 18, CourseId = 3, ScheduleAt = new DateTime(2025, 11, 13, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 19, CourseId = 3, ScheduleAt = new DateTime(2025, 11, 14, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 20, CourseId = 3, ScheduleAt = new DateTime(2025, 11, 15, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 21, CourseId = 3, ScheduleAt = new DateTime(2025, 11, 16, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 22, CourseId = 4, ScheduleAt = new DateTime(2025, 11, 10, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 23, CourseId = 4, ScheduleAt = new DateTime(2025, 11, 11, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 24, CourseId = 4, ScheduleAt = new DateTime(2025, 11, 12, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 25, CourseId = 4, ScheduleAt = new DateTime(2025, 11, 13, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 26, CourseId = 4, ScheduleAt = new DateTime(2025, 11, 14, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 27, CourseId = 4, ScheduleAt = new DateTime(2025, 11, 15, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 28, CourseId = 4, ScheduleAt = new DateTime(2025, 11, 16, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 29, CourseId = 5, ScheduleAt = new DateTime(2025, 11, 10, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 30, CourseId = 5, ScheduleAt = new DateTime(2025, 11, 11, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 31, CourseId = 5, ScheduleAt = new DateTime(2025, 11, 12, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 32, CourseId = 5, ScheduleAt = new DateTime(2025, 11, 13, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 33, CourseId = 5, ScheduleAt = new DateTime(2025, 11, 14, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 34, CourseId = 5, ScheduleAt = new DateTime(2025, 11, 15, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 35, CourseId = 5, ScheduleAt = new DateTime(2025, 11, 16, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 36, CourseId = 6, ScheduleAt = new DateTime(2025, 11, 10, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 37, CourseId = 6, ScheduleAt = new DateTime(2025, 11, 11, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 38, CourseId = 6, ScheduleAt = new DateTime(2025, 11, 12, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 39, CourseId = 6, ScheduleAt = new DateTime(2025, 11, 13, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 40, CourseId = 6, ScheduleAt = new DateTime(2025, 11, 14, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 41, CourseId = 6, ScheduleAt = new DateTime(2025, 11, 15, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 42, CourseId = 6, ScheduleAt = new DateTime(2025, 11, 16, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 43, CourseId = 6, ScheduleAt = new DateTime(2025, 10, 11, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 44, CourseId = 6, ScheduleAt = new DateTime(2025, 10, 12, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 45, CourseId = 6, ScheduleAt = new DateTime(2025, 10, 13, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 46, CourseId = 6, ScheduleAt = new DateTime(2025, 10, 14, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 47, CourseId = 6, ScheduleAt = new DateTime(2025, 10, 15, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 48, CourseId = 6, ScheduleAt = new DateTime(2025, 10, 16, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 49, CourseId = 6, ScheduleAt = new DateTime(2025, 10, 10, 04, 00, 00, DateTimeKind.Utc) }
            );

            mb.Entity<PaymentMethod>().HasData(
                new PaymentMethod { Id = 1, Title = "Gopay", ImageUrl = "images/Payments/Gopay.svg", IsActive = true },
                new PaymentMethod { Id = 2, Title = "OVO", ImageUrl = "images/Payments/OVO.svg", IsActive = true },
                new PaymentMethod { Id = 3, Title = "DANA", ImageUrl = "images/Payments/DANA.svg", IsActive = true },
                new PaymentMethod { Id = 4, Title = "Mandiri", ImageUrl = "images/Payments/Mandiri.svg", IsActive = true },
                new PaymentMethod { Id = 5, Title = "BCA", ImageUrl = "images/Payments/BCA.svg", IsActive = true },
                new PaymentMethod { Id = 6, Title = "BNI", ImageUrl = "images/Payments/BNI.svg", IsActive = true }
            );

            // mb.Entity<Cart>().HasData(
            //     new Cart { Id = 1, UserId = 2, CreatedAt = new DateTime(2025, 11, 24, 06, 00, 00, DateTimeKind.Utc), UpdatedAt = new DateTime(2025, 11, 24, 06, 00, 00, DateTimeKind.Utc) },
            //     new Cart { Id = 2, UserId = 3, CreatedAt = new DateTime(2025, 11, 24, 06, 00, 00, DateTimeKind.Utc), UpdatedAt = new DateTime(2025, 11, 24, 06, 00, 00, DateTimeKind.Utc) },
            //     new Cart { Id = 3, UserId = 4, CreatedAt = new DateTime(2025, 11, 24, 06, 00, 00, DateTimeKind.Utc), UpdatedAt = new DateTime(2025, 11, 24, 06, 00, 00, DateTimeKind.Utc) },
            //     new Cart { Id = 4, UserId = 5, CreatedAt = new DateTime(2025, 11, 24, 06, 00, 00, DateTimeKind.Utc), UpdatedAt = new DateTime(2025, 11, 24, 06, 00, 00, DateTimeKind.Utc) },
            //     new Cart { Id = 5, UserId = 6, CreatedAt = new DateTime(2025, 11, 24, 06, 00, 00, DateTimeKind.Utc), UpdatedAt = new DateTime(2025, 11, 24, 06, 00, 00, DateTimeKind.Utc) },
            //     new Cart { Id = 6, UserId = 7, CreatedAt = new DateTime(2025, 11, 24, 06, 00, 00, DateTimeKind.Utc), UpdatedAt = new DateTime(2025, 11, 24, 06, 00, 00, DateTimeKind.Utc) }
            // );

            // mb.Entity<MyCourse>().HasData(
            //     new MyCourse { Id = 1, UserId = 2, CourseId = 1, ScheduleId = 1, CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            //     new MyCourse { Id = 2, UserId = 2, CourseId = 2, ScheduleId = 1, CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            //     new MyCourse { Id = 3, UserId = 2, CourseId = 4, ScheduleId = 3, CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            //     new MyCourse { Id = 4, UserId = 3, CourseId = 1, ScheduleId = 1, CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            //     new MyCourse { Id = 5, UserId = 3, CourseId = 2, ScheduleId = 1, CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            //     new MyCourse { Id = 6, UserId = 3, CourseId = 5, ScheduleId = 3, CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            //     new MyCourse { Id = 7, UserId = 4, CourseId = 2, ScheduleId = 1, CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            //     new MyCourse { Id = 8, UserId = 4, CourseId = 3, ScheduleId = 1, CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow },
            //     new MyCourse { Id = 9, UserId = 4, CourseId = 6, ScheduleId = 3, CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow }
            // );

            // mb.Entity<CartItem>().HasData(
            //     new CartItem { Id = 1, CartId = 4, CourseId = 1, ScheduleId = 1 },
            //     new CartItem { Id = 2, CartId = 4, CourseId = 2, ScheduleId = 10 },
            //     new CartItem { Id = 3, CartId = 4, CourseId = 4, ScheduleId = 23 },
            //     new CartItem { Id = 4, CartId = 5, CourseId = 1, ScheduleId = 2 },
            //     new CartItem { Id = 5, CartId = 5, CourseId = 2, ScheduleId = 11 },
            //     new CartItem { Id = 6, CartId = 5, CourseId = 5, ScheduleId = 31 },
            //     new CartItem { Id = 7, CartId = 6, CourseId = 2, ScheduleId = 13 },
            //     new CartItem { Id = 8, CartId = 6, CourseId = 3, ScheduleId = 17 },
            //     new CartItem { Id = 9, CartId = 6, CourseId = 6, ScheduleId = 41 }
            // );

            // mb.Entity<Invoice>().HasData(
            //     new Invoice { Id = 1, UserId = 2, PaymentMethodId = 1, NumberInvoice = "INV-1001", TotalAmount = 600000, PaidAt = DateTimeOffset.UtcNow, CreatedAt = DateTimeOffset.UtcNow }
            // );

            // mb.Entity<InvoiceItem>().HasData(
            //     new InvoiceItem { Id = 1, InvoiceId = 1, CourseId = 1, ScheduleId = 1 },
            //     new InvoiceItem { Id = 2, InvoiceId = 1, CourseId = 2, ScheduleId = 3 }
            // );
        }

        private void GenerateCourseSeed(ModelBuilder mb)
        {
            var now = new DateTime(2025, 10, 25);
            var rand = new Random(12345);

            var categories = new[]
            {
                new { Id = 1, Title = "Arabic", ImagePrefix = "Arabic" },
                new { Id = 2, Title = "Deutsch", ImagePrefix = "Deutsch" },
                new { Id = 3, Title = "English", ImagePrefix = "English" },
                new { Id = 4, Title = "French", ImagePrefix = "French" },
                new { Id = 5, Title = "Indonesian", ImagePrefix = "Indonesian" },
                new { Id = 6, Title = "Japanesee", ImagePrefix = "Japanesee" },
                new { Id = 7, Title = "Mandarin", ImagePrefix = "Mandarin" },
                new { Id = 8, Title = "Melayu", ImagePrefix = "Melayu" }
            };

            var courses = new List<Course>();
            int id = 1;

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
                    string imageUrl = $"images/Class/{cat.ImagePrefix}-{i-1}.svg";
                    string description = BuildTwoParagraphDescription(cat.Title, levelLabel, title);
                    var createdAt = now.AddDays(-rand.Next(1, 400));
                    var updatedAt = createdAt.AddDays(rand.Next(0, 90));

                    courses.Add(new Course
                    {
                        Id = id++,
                        CategoryId = cat.Id,
                        Title = title,
                        Description = description,
                        // ImageUrl = imageUrl, // uncomment jika sudah ada gambar unntuk setiap course
                        ImageUrl = "",
                        Price = price,
                        IsActive = true,
                        CreatedAt = createdAt,
                        UpdatedAt = updatedAt
                    });
                }
            }

            mb.Entity<Course>().HasData(courses.ToArray());
        }

        private decimal NextPrice(Random r, int min, int max)
        {
            int val = r.Next(min, max + 1);
            int rounded = (val / 1000) * 1000;
            return (decimal)rounded;
        }

        private string BuildTwoParagraphDescription(string category, string level, string courseName)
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

    }

}