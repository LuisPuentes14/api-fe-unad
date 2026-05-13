using Cie_co.Aplication.DTOs.Input;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Commands.CreateSalesInvoice.Validation
{
    public record InvoiceValidationCommand(InvoiceDTO InvoiceDTO) : IRequest;     
}
