using AutoMapper;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Exceptions;

namespace MyApp.WebAPI.Services
{
    public class PaymentMethodService : IPaymentMethodService
    {
        private readonly DlanguageDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<PaymentMethodService> _logger;

        public PaymentMethodService(DlanguageDbContext context, IMapper mapper, ILogger<PaymentMethodService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<IEnumerable<PaymentMethodDto>> GetAllPaymentMethodsAsync()
        {
            var items = await _context.PaymentMethods
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ProjectTo<PaymentMethodDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return items;
        }
        public async Task<PaymentMethodDto?> GetPaymentMethodByIdAsync(int id)
        {
            var item = await _context.PaymentMethods
                .AsNoTracking()
                .Where(c => c.Id == id)
                .ProjectTo<PaymentMethodDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (item == null) throw new NotFoundException($"Payment Method dengan ID: {id} tidak ditemukan", new { id });

            return item;
        }
                public async Task<PaymentMethodDto> CreatePaymentMethodAsync(CreatePaymentMethodDto createPaymentMethodDto)
        {
            // Validasi duplikasi nama (case-insensitive)
            var existingMethod = await _context.PaymentMethods
                .FirstOrDefaultAsync(pm => pm.Title.ToLower() == createPaymentMethodDto.Title.ToLower());
                
            if (existingMethod != null)
            {
                _logger.LogWarning("Attempt to create payment method with existing name: {Title}", createPaymentMethodDto.Title);
                throw new InvalidOperationException($"Metode pembayaran dengan nama '{createPaymentMethodDto.Title}' sudah ada.");
            }

            var paymentMethod = _mapper.Map<PaymentMethod>(createPaymentMethodDto);
            _context.PaymentMethods.Add(paymentMethod);

            try
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation("PaymentMethod created: {PaymentMethodName} with ID: {PaymentMethodId}",
                    paymentMethod.Title, paymentMethod.Id);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Gagal menambahkan PaymentMethod: {PaymentMethodName}", paymentMethod.Title);
                throw new ApplicationException("Gagal menyimpan data PaymentMethod ke database.", ex);
            }

            return _mapper.Map<PaymentMethodDto>(paymentMethod);
        }

        public async Task<PaymentMethodDto?> UpdatePaymentMethodAsync(int id, UpdatePaymentMethodDto updatePaymentMethodDto)
        {
            var paymentMethod = await _context.PaymentMethods.FindAsync(id);
            if (paymentMethod == null)
            {
                return null;
            }

            // Validasi duplikasi nama (kecuali untuk record yang sama)
            var existingMethod = await _context.PaymentMethods
                .FirstOrDefaultAsync(pm => pm.Title.ToLower() == updatePaymentMethodDto.Title.ToLower() && pm.Id != id);
                
            if (existingMethod != null)
            {
                _logger.LogWarning("Attempt to update payment method with existing name: {Title}", updatePaymentMethodDto.Title);
                throw new InvalidOperationException($"Metode pembayaran dengan nama '{updatePaymentMethodDto.Title}' sudah ada.");
            }

            _mapper.Map(updatePaymentMethodDto, paymentMethod);
            paymentMethod.UpdatedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("PaymentMethod updated: {PaymentMethodName} with ID: {PaymentMethodId}",
                paymentMethod.Title, paymentMethod.Id);

            return _mapper.Map<PaymentMethodDto>(paymentMethod);
        }

        public async Task<bool> DeletePaymentMethodAsync(int id)
        {
            var paymentMethod = await _context.PaymentMethods.FindAsync(id);
            if (paymentMethod == null)
            {
                return false;
            }

            _context.PaymentMethods.Remove(paymentMethod);
            await _context.SaveChangesAsync();

            _logger.LogInformation("PaymentMethod deleted: {PaymentMethodName} with ID: {PaymentMethodId}",
                paymentMethod.Title, paymentMethod.Id);

            return true;
        }
        
        public async Task<bool> PaymentMethodExistsAsync(int id)
        {
            return await _context.PaymentMethods.AnyAsync(c => c.Id == id);
        }

    }
}