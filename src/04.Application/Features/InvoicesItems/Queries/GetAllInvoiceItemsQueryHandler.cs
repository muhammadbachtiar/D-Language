using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.InvoiceItems.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.InvoiceItems.Handlers
{
    public class GetAllInvoiceItemsQueryHandler : IRequestHandler<GetAllInvoiceItemsQuery, IEnumerable<InvoiceItemDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllInvoiceItemsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InvoiceItemDto>> Handle(GetAllInvoiceItemsQuery request, CancellationToken cancellationToken)
        {
            var invoiceItems = await _unitOfWork.InvoiceItems.GetAllAsync();
            return _mapper.Map<IEnumerable<InvoiceItemDto>>(invoiceItems);
        }
    }
}