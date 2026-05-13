using Cie_co.Aplication.DTOs.Input;
using Cie_co.Aplication.DTOs.Output;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Commands.CreateSalesInvoice.SendSetTest
{
    public record InvoiceSendTestCommand(InvoiceDTO InvoiceDTO, byte[] xmlInvoice, X509Certificate2 certificate) : IRequest<DianResponseDto>;    
}
