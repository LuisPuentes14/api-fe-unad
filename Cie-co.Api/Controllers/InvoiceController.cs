using Cie_co.Aplication.DTOs.Input;
using Cie_co.Aplication.DTOs.Output;
using Cie_co.Aplication.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cie_co.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly ICreateSalesInvoiceUseCase _createSalesInvoiceUseCase;
     
        public InvoiceController(
            ICreateSalesInvoiceUseCase createSalesInvoiceUseCase
            )
        {
            _createSalesInvoiceUseCase = createSalesInvoiceUseCase;
   
        }


        [HttpPost]
        public async Task<ActionResult<InvoiceResponseDTO>> CreateSaleInvoice([FromBody] InvoiceDTO invoiceDTO)
        {
            try
            {
                return await _createSalesInvoiceUseCase.Execute(invoiceDTO);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(503, new { message = ex.Message });
            }
        }

        
    }
}
