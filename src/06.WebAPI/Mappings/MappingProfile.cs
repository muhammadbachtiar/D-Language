using AutoMapper;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();

            CreateMap<User, UserDto>();
            CreateMap<CreateUserDto, User>();
            CreateMap<CreateUserAdminDto, User>();
            CreateMap<UpdateUserDto, User>()
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.Role, opt => opt.Condition(src => src.Role != null))
                .ForMember(dest => dest.IsActive, opt => opt.Condition(src => src.IsActive.HasValue));

            CreateMap<Schedule, ScheduleDto>()
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course != null ? src.Course.Title : null));
            CreateMap<CreateScheduleDto, Schedule>();


            CreateMap<CartItem, CartItemDto>()
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course != null ? src.Course.Title : null))
                .ForMember(dest => dest.ScheduleAt, opt => opt.MapFrom(src => src.Schedule != null ? src.Schedule.ScheduleAt : DateTime.MinValue))
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course != null ? src.Course.Title : null))
                .ForMember(dest => dest.ScheduleAt, opt => opt.MapFrom(src => src.Schedule != null ? src.Schedule.ScheduleAt : DateTime.MinValue));
            CreateMap<CreateCartItemDto, CartItem>();
            CreateMap<UpdateCartItemDto, CartItem>();

            CreateMap<Course, CourseDto>()
                .ForMember(dest => dest.CategoryTitle, opt => opt.MapFrom(src => src.Category != null ? src.Category.Title : null));
            CreateMap<CreateCourseDto, Course>();
            CreateMap<UpdateCourseDto, Course>();

            CreateMap<Cart, CartDto>();
            CreateMap<CreateCartDto, Cart>();
            CreateMap<UpdateCartDto, Cart>();

            CreateMap<PaymentMethod, PaymentMethodDto>();
            CreateMap<CreatePaymentMethodDto, PaymentMethod>();
            CreateMap<UpdatePaymentMethodDto, PaymentMethod>();

            CreateMap<MyCourse, MyCourseDto>()
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course != null ? src.Course.Title : null))
                .ForMember(dest => dest.CategoryTitle, opt => opt.MapFrom(src => src.Course != null && src.Course.Category != null ? src.Course.Category.Title : null))
                .ForMember(dest => dest.ScheduleAt, opt => opt.MapFrom(src => src.Schedule != null ? src.Schedule.ScheduleAt : DateTimeOffset.MinValue));
            CreateMap<CreateMyCourseDto, MyCourse>();
            CreateMap<UpdateMyCourseDto, MyCourse>();

            CreateMap<Invoice, InvoiceDto>()
                .ForMember(dest => dest.Useremail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Name : null))
                .ForMember(dest => dest.TotalCourse, opt => opt.MapFrom(src => src.Items.Count))
                .ForMember(dest => dest.InvoiceItem, opt => opt.MapFrom(src => src.Items));
            CreateMap<CreateInvoiceDto, Invoice>();

            CreateMap<InvoiceItem, InvoiceItemDto>()
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course != null ? src.Course.Title : null))
                .ForMember(dest => dest.CategoryTitle, opt => opt.MapFrom(src => src.Course != null && src.Course.Category != null ? src.Course.Category.Title : null))
                .ForMember(dest => dest.ScheduleAt, opt => opt.MapFrom(src => src.Schedule != null ? src.Schedule.ScheduleAt : DateTimeOffset.MinValue));
            CreateMap<CreateInvoiceItemDto, InvoiceItem>();
        }
    }
}
