using AutoMapper;
using MediatR;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Features.Carts.Commands;
using MyApp.WebAPI.Repositories.Interfaces;

namespace MyApp.WebAPI.Features.Carts.Handlers
{
    public class UpdateCartCommandHandler : IRequestHandler<UpdateCartCommand, CartDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateCartCommandHandler> _logger;

        public UpdateCartCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<UpdateCartCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CartDto?> Handle(UpdateCartCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var cart = await _unitOfWork.Carts.GetByIdWithDetailsAsync(request.Id);
                if (cart == null)
                {
                    return null;
                }

                _mapper.Map(request.CartDto, cart);
                cart.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.Carts.UpdateAsync(cart);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Cart updated with ID: {CartId}", cart.Id);

                return _mapper.Map<CartDto>(cart);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating cart with ID: {CartId}", request.Id);
                throw;
            }
        }
    }
}