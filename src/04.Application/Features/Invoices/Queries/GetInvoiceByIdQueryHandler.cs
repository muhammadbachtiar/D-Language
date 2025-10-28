using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.Invoices.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.Invoices.Handlers
{
    public class GetInvoiceByIdQueryHandler : IRequestHandler<GetInvoiceByIdQuery, InvoiceDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetInvoiceByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<InvoiceDto?> Handle(GetInvoiceByIdQuery request, CancellationToken cancellationToken)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdWithDetailsAsync(request.Id);

            if (invoice == null)
            {
                throw new NotFoundException($"Invoice dengan ID:{request.Id} tidak ditemukan", new { request.Id });
            }

            return _mapper.Map<InvoiceDto>(invoice);
        }
    }
}