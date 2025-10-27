using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Invoices.Queries;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace MyApp.Application.Features.Invoices.Handlers
{
    public class GetMyInvoicesQueryHandler : IRequestHandler<GetMyInvoicesQuery, IEnumerable<InvoiceDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetMyInvoicesQueryHandler> _logger;

        public GetMyInvoicesQueryHandler(
            IUnitOfWork unitOfWork, 
            IMapper mapper,
            ILogger<GetMyInvoicesQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<InvoiceDto>> Handle(GetMyInvoicesQuery request, CancellationToken cancellationToken)
        {
            var invoices = await _unitOfWork.Invoices.GetMyInvoicesAsync(request.UserId);
            
            _logger.LogInformation("Retrieved {Count} invoices for User: {UserId}", invoices.Count(), request.UserId);
            
            return _mapper.Map<IEnumerable<InvoiceDto>>(invoices);
        }
    }
}