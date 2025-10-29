using AutoMapper;
using MyApp.Shared.DTOs;
using MyApp.Domain.Entities;

namespace MyApp.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            ConfigureAuthMappings();
            ConfigureUserMappings();
            ConfigureCategoryMappings();
            ConfigureCourseMappings();
            ConfigureScheduleMappings();
            ConfigureCartMappings();
            ConfigurePaymentMappings();
            ConfigureMyCourseMappings();
            ConfigureInvoiceEntityMappings();
            ConfigureInvoiceItemEntityMappings();
        }

        private void ConfigureAuthMappings()
        {
            CreateMap<User, ResetPasswordDto>();
            CreateMap<User, RequestPasswordResetDto>();

            CreateMap<RegisterRequestDto, User>()
                 .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                 .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                 .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                 .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                 .ForMember(dest => dest.Role, opt => opt.MapFrom(src => UserRole.User))
                 .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => false))
                 .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                 .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                 .ForMember(dest => dest.Id, opt => opt.Ignore())
                 .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
                 .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore())
                 .ForMember(dest => dest.Cart, opt => opt.Ignore())
                 .ForMember(dest => dest.Invoices, opt => opt.Ignore())
                 .ForMember(dest => dest.MyCourses, opt => opt.Ignore());

        }

        private void ConfigureUserMappings()
        {
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()))
                .ForMember(dest => dest.Claims, opt => opt.MapFrom(src => new List<ClaimDto>()));

            CreateMap<CreateUserDto, User>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                 .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                 .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                 .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                 .ForMember(dest => dest.Role, opt => opt.MapFrom(src => UserRole.User)) 
                 .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => false))
                 .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                 .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                 .ForMember(dest => dest.Id, opt => opt.Ignore())
                 .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
                 .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore())
                 .ForMember(dest => dest.Cart, opt => opt.Ignore())
                 .ForMember(dest => dest.Invoices, opt => opt.Ignore())
                 .ForMember(dest => dest.MyCourses, opt => opt.Ignore());


            CreateMap<CreateUserAdminDto, User>()
                 .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                 .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                 .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                 .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                 .ForMember(dest => dest.Role, opt => opt.MapFrom(src => UserRole.Admin)) 
                 .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => true))
                 .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                 .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                 .ForMember(dest => dest.Id, opt => opt.Ignore())
                 .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
                 .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore())
                 .ForMember(dest => dest.Cart, opt => opt.Ignore())
                 .ForMember(dest => dest.Invoices, opt => opt.Ignore())
                 .ForMember(dest => dest.MyCourses, opt => opt.Ignore());


            CreateMap<UpdateUserDto, User>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Role, opt => opt.Condition(src => src.Role != null))
                .ForMember(dest => dest.IsActive, opt => opt.Condition(src => src.IsActive.HasValue))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
                .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore())
                .ForMember(dest => dest.Cart, opt => opt.Ignore())
                .ForMember(dest => dest.Invoices, opt => opt.Ignore())
                .ForMember(dest => dest.MyCourses, opt => opt.Ignore());
        }

        private void ConfigureCategoryMappings()
        {
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();
        }

        private void ConfigureCourseMappings()
        {
            CreateMap<Course, CourseDto>()
                .ForMember(dest => dest.CategoryTitle, opt => opt.MapFrom(src => src.Category != null ? src.Category.Title : null));
            CreateMap<CreateCourseDto, Course>();
            CreateMap<UpdateCourseDto, Course>();
        }

        private void ConfigureScheduleMappings()
        {
            CreateMap<Schedule, ScheduleDto>()
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course != null ? src.Course.Title : null));
            CreateMap<CreateScheduleDto, Schedule>();
            CreateMap<UpdateScheduleDto, Schedule>();
        }

        private void ConfigureCartMappings()
        {
            CreateMap<CartItem, CartItemDto>()
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course != null ? src.Course.Title : null))
                .ForMember(dest => dest.ScheduleAt, opt => opt.MapFrom(src => src.Schedule != null ? src.Schedule.ScheduleAt : DateTime.MinValue))
                .ForMember(dest => dest.Course, opt => opt.MapFrom(src => src.Course))
                .ForMember(dest => dest.Schedule, opt => opt.MapFrom(src => src.Schedule)); 
            CreateMap<CreateCartItemDto, CartItem>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow));
            CreateMap<UpdateCartItemDto, CartItem>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow));

            CreateMap<Cart, CartDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Name : null))
                .ForMember(dest => dest.CartItems, opt => opt.MapFrom(src => src.CartItems));
            CreateMap<CreateCartDto, Cart>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow));
            CreateMap<UpdateCartDto, Cart>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow));

            CreateMap<int, Cart>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.CartItems, opt => opt.Ignore());
        }

        private void ConfigurePaymentMappings()
        {
            CreateMap<PaymentMethod, PaymentMethodDto>();
            CreateMap<CreatePaymentMethodDto, PaymentMethod>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<UpdatePaymentMethodDto, PaymentMethod>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }

        private void ConfigureMyCourseMappings()
        {
            CreateMap<MyCourse, MyCourseDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User!.Name))
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Course!.CategoryId))
                .ForMember(dest => dest.CategoryTitle, opt => opt.MapFrom(src => src.Course!.Category!.Title))
                .ForMember(dest => dest.CourseId, opt => opt.MapFrom(src => src.CourseId))
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course!.Title))
                .ForMember(dest => dest.CourseImageUrl, opt => opt.MapFrom(src => src.Course!.ImageUrl))
                .ForMember(dest => dest.CoursePrice, opt => opt.MapFrom(src => src.Course!.Price))
                .ForMember(dest => dest.ScheduleId, opt => opt.MapFrom(src => src.ScheduleId))
                .ForMember(dest => dest.ScheduleAt, opt => opt.MapFrom(src => src.Schedule!.ScheduleAt));
            CreateMap<CreateMyCourseDto, MyCourse>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Course, opt => opt.Ignore())
                .ForMember(dest => dest.Schedule, opt => opt.Ignore());
            CreateMap<UpdateMyCourseDto, MyCourse>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Course, opt => opt.Ignore())
                .ForMember(dest => dest.Schedule, opt => opt.Ignore());
        }

        private void ConfigureInvoiceEntityMappings()
        {
            CreateMap<Invoice, InvoiceDto>()
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Name : null))
                .ForMember(dest => dest.PaymentMethodName, opt => opt.MapFrom(src => src.PaymentMethod != null ? src.PaymentMethod.Title : null))
                .ForMember(dest => dest.PaymentMethodImageUrl, opt => opt.MapFrom(src => src.PaymentMethod != null ? src.PaymentMethod.ImageUrl : null))
                .ForMember(dest => dest.TotalCourse, opt => opt.MapFrom(src => src.Items.Count))
                .ForMember(dest => dest.InvoiceItem, opt => opt.MapFrom(src => src.Items));
                
            CreateMap<CreateInvoiceDto, Invoice>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.NumberInvoice, opt => opt.Ignore())
                .ForMember(dest => dest.PaidAt, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.PaymentMethod, opt => opt.Ignore())
                .ForMember(dest => dest.Items, opt => opt.Ignore());
        }

        private void ConfigureInvoiceItemEntityMappings()
        {
            CreateMap<InvoiceItem, InvoiceItemDto>()
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course != null ? src.Course.Title : null))
                .ForMember(dest => dest.CategoryTitle, opt => opt.MapFrom(src => src.Course != null && src.Course.Category != null ? src.Course.Category.Title : null)) // Ini tetap sama
                .ForMember(dest => dest.ScheduleAt, opt => opt.MapFrom(src => src.Schedule != null ? src.Schedule.ScheduleAt : DateTimeOffset.MinValue))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price));
                
            CreateMap<CreateInvoiceItemDto, InvoiceItem>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Price, opt => opt.Ignore())
                .ForMember(dest => dest.Invoice, opt => opt.Ignore())
                .ForMember(dest => dest.Course, opt => opt.Ignore())
                .ForMember(dest => dest.Schedule, opt => opt.Ignore());
        }
    }
}