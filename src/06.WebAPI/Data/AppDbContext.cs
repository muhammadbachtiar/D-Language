
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Data
{
    public class DlanguageDbContext : DbContext
    {
        public DlanguageDbContext(DbContextOptions<DlanguageDbContext> options) : base(options)
        {

        }

        public DbSet<User> Users => Set<User>();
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
            // ConfigurePaymentMethod(modelBuilder);
            // ConfigureCart(modelBuilder);
            ConfigureCartItem(modelBuilder);
            // ConfigureInvoice(modelBuilder);
            ConfigureMyCourse(modelBuilder);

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
                entity.HasKey(e => e.Id);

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
                entity.Property(e => e.Password)
                      .IsRequired()
                      .HasMaxLength(255)
                      .HasComment("User password");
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
                entity.Property(e => e.Description)
                      .IsRequired()
                      .HasMaxLength(1000)
                      .HasComment("Category description");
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
                      .HasMaxLength(1000)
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
                    .WithMany()
                    .HasForeignKey(ci => ci.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ci => ci.Schedule)
                    .WithMany()
                    .HasForeignKey(ci => ci.ScheduleId)
                    .OnDelete(DeleteBehavior.Restrict);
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

                entity.HasIndex(e => new { e.UserId, e.CourseId })
                      .IsUnique()
                      .HasDatabaseName("UX_MyCourses_UserId_CourseId");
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
            mb.Entity<User>().HasData(
                new User { Id = 1, Name = "Admin", Email = "admin@email.com", Password = "admin123", Role = UserRole.Admin, IsActive = true },
                new User { Id = 2, Name = "Budi", Email = "budi@email.com", Password = "user123", Role = UserRole.User, IsActive = true }
            );

            mb.Entity<Category>().HasData(
                new Category { Id = 1, Title = "Bahasa", Description = "Kategori untuk kursus bahasa", ImageUrl = "bahasa.jpg" },
                new Category { Id = 2, Title = "English", Description = "Kategori untuk kursus bahasa Inggris", ImageUrl = "english.jpg" },
                new Category { Id = 3, Title = "Japan", Description = "Kategori untuk kursus bahasa Jepang", ImageUrl = "japan.jpg" }
            );

            mb.Entity<Course>().HasData(
                new Course { Id = 1, Title = "Bahasa Indonesia Junior", Description = "Belajar bahasa Indonesia untuk pemula", ImageUrl = "bahasa.jpg", Price = 1500000m, CategoryId = 1 },
                new Course { Id = 2, Title = "Bahasa Inggris Junior", Description = "Belajar bahasa Inggris untuk pemula", ImageUrl = "english.jpg", Price = 1750000m, CategoryId = 2 },
                new Course { Id = 3, Title = "Belajar Jepang", Description = "Prinsip dasar bahasa Jepang", ImageUrl = "japan.jpg", Price = 1200000m, CategoryId = 3 }
            );
            mb.Entity<Schedule>().HasData(
                new Schedule { Id = 1, CourseId = 1, ScheduleAt = new DateTime(2025, 10, 10, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 2, CourseId = 1, ScheduleAt = new DateTime(2025, 10, 17, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 3, CourseId = 2, ScheduleAt = new DateTime(2025, 10, 12, 04, 00, 00, DateTimeKind.Utc) },
                new Schedule { Id = 4, CourseId = 3, ScheduleAt = new DateTime(2025, 10, 15, 03, 30, 00, DateTimeKind.Utc) }
            );


            // mb.Entity<PaymentMethod>().HasData(
            //     new PaymentMethod { Id = 1, Title = "Gopay", Logo = "gopay.png" },
            //     new PaymentMethod { Id = 2, Title = "OVO", Logo = "ovo.png" },
            //     new PaymentMethod { Id = 3, Title = "Bank Transfer", Logo = "bank.png" }
            // );
            // mb.Entity<Cart>().HasData(
            //     new Cart { Id = 1, UserId = 2 }
            // );

            // mb.Entity<CartItem>().HasData(
            //     new CartItem { Id = 1, CartId = 1, CourseId = 1, Quantity = 1, UnitPrice = 1500000m },
            //     new CartItem { Id = 2, CartId = 1, CourseId = 4, Quantity = 1, UnitPrice = 700000m }
            // );

            // mb.Entity<Invoice>().HasData(
            //     new Invoice { Id = 1, NumberInvoice = "DLA-20251003-0001", UserId = 2, PaymentMethodId = 1, TotalAmount = 2200000m, Status = 0 }
            // );

            // mb.Entity<InvoiceItem>().HasData(
            //     new InvoiceItem { Id = 1, InvoiceId = 1, CourseId = 1, Quantity = 1, UnitPrice = 1500000m },
            //     new InvoiceItem { Id = 2, InvoiceId = 1, CourseId = 4, Quantity = 1, UnitPrice = 700000m }
            // );
        }
    }

}