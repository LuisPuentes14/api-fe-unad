using Cie_co.Aplication.DTOs.Input;
using Cie_co.Aplication.DTOs.Output;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Commands.CreateSalesInvoice.Save
{
    public record InvoiceSaveCommand(InvoiceDTO InvoiceDTO, DianResponseDto DianResponseDto, byte[] pdfBytes, string Xml) : IRequest;   
   
}
