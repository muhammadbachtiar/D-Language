using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base;
using MyApp.Domain.Entities;
using MyApp.Application.Features.Invoices.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.Invoices.Handlers
{
    public class GetAllInvoicesQueryHandler : IRequestHandler<GetAllInvoicesQuery, PagedResponse<IEnumerable<InvoiceDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllInvoicesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PagedResponse<IEnumerable<InvoiceDto>>> Handle(GetAllInvoicesQuery request, CancellationToken cancellationToken)
        {
            var (invoices, totalCount) = await _unitOfWork.Invoices.GetAllAsync(
                request.Parameters, 
                request.SearchTerm
            );
            
            var invoiceDtos = _mapper.Map<IEnumerable<InvoiceDto>>(invoices);

            // Buat PagedResponse
            return PagedResponse<IEnumerable<InvoiceDto>>.Create(
                invoiceDtos,
                request.Parameters.PageNumber,
                request.Parameters.PageSize,
                totalCount
            );
        }
    }
}