
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using MyApp.Domain.Entities;

namespace MyApp.Infrastructure.Data
{
    public class DlanguageDbContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        private const string DEFAULT_DECIMAL_PRECISION = "decimal(18,2)";
        private const string DEFAULT_STRING_COLLATION = "SQL_Latin1_General_CP1_CI_AS";
        public DlanguageDbContext(DbContextOptions<DlanguageDbContext> options) : base(options)
        {

        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Schedule> Schedules => Set<Schedule>();
        public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

        public DbSet<MyCourse> MyCourses => Set<MyCourse>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ========== ENTITY CONFIGURATIONS ==========
            ConfigureUser(builder);
            ConfigureCategory(builder);
            ConfigureCourse(builder);
            ConfigureSchedule(builder);
            ConfigurePaymentMethod(builder);
            ConfigureCart(builder);
            ConfigureCartItem(builder);
            ConfigureInvoice(builder);
            ConfigureInvoiceItem(builder);
            ConfigureMyCourse(builder);

            // ========== IGNORE UNUSED IDENTITY TABLES ==========
            // Tabel ini tidak akan dibuat di database
            builder.Ignore<IdentityRole<int>>();
            builder.Ignore<IdentityUserRole<int>>();
            builder.Ignore<IdentityUserClaim<int>>();
            builder.Ignore<IdentityUserLogin<int>>();
            builder.Ignore<IdentityUserToken<int>>();
            builder.Ignore<IdentityRoleClaim<int>>();
            
            // ========== GLOBAL CONFIGURATIONS ==========
            ApplyGlobalConfigurations(builder);
        }

        private static void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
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
        private static void ConfigureCategory(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(120)
                      .UseCollation(DEFAULT_STRING_COLLATION)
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
                      .UseCollation(DEFAULT_STRING_COLLATION)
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
        private static void ConfigureCourse(ModelBuilder modelBuilder)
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
                      .HasColumnType(DEFAULT_DECIMAL_PRECISION)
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
        private static void ConfigureSchedule(ModelBuilder modelBuilder)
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

        private static void ConfigureCart(ModelBuilder modelBuilder)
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

        private static void ConfigureCartItem(ModelBuilder modelBuilder)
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


        private static void ConfigureMyCourse(ModelBuilder modelBuilder)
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
        private static void ConfigurePaymentMethod(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PaymentMethod>(entity =>
            {
                entity.ToTable("PaymentMethods");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(100)
                      .UseCollation(DEFAULT_STRING_COLLATION)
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

        private static void ConfigureInvoice(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.ToTable("Invoices");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.NumberInvoice)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(e => e.TotalAmount)
                      .HasColumnType(DEFAULT_DECIMAL_PRECISION);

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

        private static void ConfigureInvoiceItem(ModelBuilder modelBuilder)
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
                      .HasColumnType(DEFAULT_DECIMAL_PRECISION)
                      .HasComment("Price at the time of purchase");
            });
        }

        private static void ApplyGlobalConfigurations(ModelBuilder modelBuilder)
        {
            // ========== GLOBAL NAMING CONVENTIONS ==========

            // Configure semua string properties untuk use NVARCHAR instead of NVARCHAR(MAX)
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    // Set default max length untuk string
                    if (property.ClrType == typeof(string) && property.GetMaxLength() == null)
                    {
                        property.SetMaxLength(255); // Default max length
                    }

                    // Configure decimal properties (MERGED IF STATEMENT)
                    if ((property.ClrType == typeof(decimal) || property.ClrType == typeof(decimal?)) && property.GetColumnType() == null)
                    {
                        property.SetColumnType(DEFAULT_DECIMAL_PRECISION); // Default decimal precision
                    }
                }
            }
        }
    }

}