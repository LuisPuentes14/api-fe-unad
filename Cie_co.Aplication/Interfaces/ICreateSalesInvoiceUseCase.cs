using Cie_co.Aplication.DTOs.Input;
using Cie_co.Aplication.DTOs.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Interfaces
{
    public interface ICreateSalesInvoiceUseCase
    {
       Task<InvoiceResponseDTO> Execute(InvoiceDTO invoiceDTO);
    }
}
