using AutoMapper;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using Microsoft.EntityFrameworkCore;
using AutoMapper.QueryableExtensions;
using MyApp.WebAPI.Exceptions;

namespace MyApp.WebAPI.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly DlanguageDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(DlanguageDbContext context, IMapper mapper, ILogger<CategoryService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _context.Categories
                .OrderBy(c => c.Id)
                .ToListAsync();

            if (categories == null || !categories.Any()) throw new NotFoundException($"Belum ada kategori yang ditambahkan");

            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var category = await _context.Categories
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();

            if (category == null) throw new NotFoundException($"Kategori dengan ID:{id} tidak ditemukan", new { CategoryId = id });

            return category != null ? _mapper.Map<CategoryDto>(category) : null;
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            var category = _mapper.Map<Category>(createCategoryDto);
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Category created: {CategoryName} with ID: {CategoryId}",
                category.Title, category.Id);
            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto?> UpdateCategoryAsync(int id, UpdateCategoryDto updateCategoryDto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return null;
            }

            var existingMethod = await _context.PaymentMethods
                .FirstOrDefaultAsync(pm => pm.Title.ToLower() == updateCategoryDto.Title.ToLower() && pm.Id != id);
                
            if (existingMethod != null)
            {
                _logger.LogWarning("Attempt to update Category with existing name: {Title}", updateCategoryDto.Title);
                throw new InvalidOperationException($"Kategori dengan nama '{updateCategoryDto.Title}' sudah ada.");
            }

            _mapper.Map(updateCategoryDto, category);
            category.UpdatedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Category updated: {CategoryName} with ID: {CategoryId}",
                category.Title, category.Id);

            return _mapper.Map<CategoryDto>(category);
        }
        //SOFT DELETE: Set IsActive = false
        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return false;
            }

            //check if category has courses
            var hasActiveCourses = await _context.Courses
                .AnyAsync(c => c.CategoryId == id);

            if (hasActiveCourses)
            {
                throw new InvalidOperationException("Cannot delete category with active courses");
            }

            category.IsActive = false;
            category.UpdatedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Category soft deleted: {Id} - {Title}", category.Id, category.Title);
            
            return true;
        }
        
        public async Task<bool> CategoryExistsAsync(int id)
        {
            return await _context.Categories.AnyAsync(c => c.Id == id);
        }
    }
}
