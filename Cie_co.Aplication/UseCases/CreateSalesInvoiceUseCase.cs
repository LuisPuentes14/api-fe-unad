
using Cie_co.Aplication.Commands.CreateSalesInvoice;
using Cie_co.Aplication.DTOs.Input;
using Cie_co.Aplication.DTOs.Output;
using Cie_co.Aplication.Interfaces;
using MediatR;


namespace Cie_co.Aplication.UseCases
{
    public class CreateSalesInvoiceUseCase : ICreateSalesInvoiceUseCase
    {
        private readonly IMediator _mediator;

        public CreateSalesInvoiceUseCase(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<InvoiceResponseDTO> Execute( InvoiceDTO invoiceDTO)
        {
            return await _mediator.Send(new CreateSalesInvoiceCommand(invoiceDTO));
        }
    }
}
