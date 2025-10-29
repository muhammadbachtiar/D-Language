using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.InvoiceItems.Commands;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.InvoiceItems.Handlers
{
    public class CreateInvoiceItemCommandHandler : IRequestHandler<CreateInvoiceItemCommand, InvoiceItemDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateInvoiceItemCommandHandler> _logger;

        public CreateInvoiceItemCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateInvoiceItemCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<InvoiceItemDto> Handle(CreateInvoiceItemCommand request, CancellationToken cancellationToken)
        {
            // Validate Invoice exists
            if (!await _unitOfWork.InvoiceItems.InvoiceExistsAsync(request.InvoiceId))
            {
                _logger.LogWarning("Invoice not found: {InvoiceId}", request.InvoiceId);
                throw new NotFoundException("Invoice does not exist.");
            }

            // Validate Course exists
            if (!await _unitOfWork.InvoiceItems.CourseExistsAsync(request.InvoiceItemDto.CourseId))
            {
                _logger.LogWarning("Course not found: {CourseId}", request.InvoiceItemDto.CourseId);
                throw new NotFoundException("Course does not exist.");
            }

            // Validate Schedule exists
            if (!await _unitOfWork.InvoiceItems.ScheduleExistsAsync(request.InvoiceItemDto.ScheduleId))
            {
                _logger.LogWarning("Schedule not found: {ScheduleId}", request.InvoiceItemDto.ScheduleId);
                throw new NotFoundException("Schedule does not exist.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var invoiceItem = _mapper.Map<InvoiceItem>(request.InvoiceItemDto);
                invoiceItem.InvoiceId = request.InvoiceId;
                invoiceItem.CreatedAt = DateTimeOffset.UtcNow;
                invoiceItem.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.InvoiceItems.CreateAsync(invoiceItem);
                await _unitOfWork.SaveChangesAsync();

                // Load with details
                var createdItem = await _unitOfWork.InvoiceItems.GetByIdWithDetailsAsync(invoiceItem.Id);

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("InvoiceItem created for Invoice: {InvoiceId}, Course: {CourseId} with ID: {InvoiceItemId}",
                    request.InvoiceId, request.InvoiceItemDto.CourseId, invoiceItem.Id);

                return _mapper.Map<InvoiceItemDto>(createdItem);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating invoice item");
                throw new ExternalServiceException(
                    "An error occurred while creating the invoice item.",
                    ex,
                    new { request.InvoiceId }
                );
            }
        }
    }
}