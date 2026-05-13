using Cie_co.Aplication.DTOs.Input;
using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.BuildPDFs
{
    public interface ISalesInvoicePdfBuilder
    {
        string BuildPdf(InvoiceDTO invoice);      
    }
}
