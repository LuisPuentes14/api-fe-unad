using Cie_co.Aplication.BuildPDFs;
using Cie_co.Aplication.DTOs.Input;
using Cie_co.Aplication.Statics;
using Cie_co.Infraestructure.BuildPDFs.Templates.Abstract;
using System.Text;



namespace Cie_co.Infraestructure.BuildPDFs
{
    public class SalesInvoicePdfBuilder : PdfBuilder , ISalesInvoicePdfBuilder
    {

        private string _template;
        private InvoiceDTO _invoice;

        public SalesInvoicePdfBuilder()
        {
            _template = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BuildPDFs", "Templates", "SalesInvoice.html"));
        }

        public string BuildPdf(InvoiceDTO invoice)
        {
            _invoice = invoice;

            WithBusiness();
            WithCustomer();
            WithProducts();
            WithTotals();
            WithQR();
            CreateResolutionText();

            return _template;
        }


        private void WithBusiness()
        {

            _template = _template
                    .Replace("{{business_name}}", _invoice.Business.Name)
                    .Replace("{{business_tax_id}}", _invoice.Business.TaxId)
                    .Replace("{{business_type_tax_regime_name}}", _invoice.Business.TypeTaxRegime.Name)
                    .Replace("{{business_andress}}", _invoice.Business.Address)
                    .Replace("{{business_phone}}", _invoice.Business.Phone)
                    .Replace("{{business_email}}", _invoice.Business.Email)
                    .Replace("{{business_invoice_number}}", _invoice.InvoiceNumber)
                    .Replace("{{business_date}}", _invoice.Date.ToString("dd-MM-yyyy"))
                    .Replace("{{business_date_expiration}}", _invoice.ExpirationDate.ToString("dd-MM-yyyy"))
                    .Replace("{{business_resolution_number}}", _invoice.Business.NumberRange.ResolutionNumber)
                    .Replace("{{business_resolution_date}}", _invoice.Business.NumberRange.ResolutionDate)
                    .Replace("{{cufe}}", _invoice.Cufe)
                    .Replace("{{business_resolution_number}}", _invoice.Business.NumberRange.ResolutionNumber);
        }


        private void WithCustomer()
        {

            _template = _template
                    .Replace("{{customer_name}}", _invoice.Customer.Name)
                    .Replace("{{customer_dni}}", _invoice.Customer.Dni)
                    .Replace("{{customer_andress}}", _invoice.Customer.Address)
                    .Replace("{{customer_city_name}}", _invoice.Customer.City.Name)
                    .Replace("{{customer_phone}}", _invoice.Customer.Phone)
                    .Replace("{{customer_email}}", _invoice.Customer.Email)
                    .Replace("{{customer_type_tax_regime_name}}", _invoice.Customer.TypeTaxRegime.Name)
                    .Replace("{{customer_type_form_payment_name}}", _invoice.PaymentDetails.TypePaymentForm.Name)
                    .Replace("{{customer_type_payment_method_name}}", _invoice.PaymentDetails.TypePaymentMethod.Name);

        }


        private void WithProducts()
        {

            StringBuilder sb = new StringBuilder();

            foreach (var product in _invoice.Products)
            {

                var taxIva = product.Taxes.FirstOrDefault(t => t.TypeTax.Code == TypeTaxStatic.IVA);
                var taxInc = product.Taxes.FirstOrDefault(t => t.TypeTax.Code == TypeTaxStatic.INC);
                var taxOthers =
                    product.Taxes
                    .Where(t => t.TypeTax.Code != TypeTaxStatic.IVA && t.TypeTax.Code != TypeTaxStatic.INC)
                    .Sum(t => t.Amount);
                var discount = product.Discounts.Sum(d => d.Amount);
                var charge = product.Charges.Sum(c => c.Amount);
                var total =
                    (product.Quantity * product.UnitPrice)
                    + (taxIva != null ? taxIva.Amount : 0)
                    + (taxInc != null ? taxInc.Amount : 0)
                    + taxOthers
                    + charge
                    - discount;


                sb.AppendLine("<tr>");
                sb.AppendLine($"  <td class=\"text-center\">{product.Code}</td>");
                sb.AppendLine($"  <td class=\"text-left\">{product.Description} </td>");
                sb.AppendLine($"  <td class=\"text-center\">{product.Quantity}</td>");
                sb.AppendLine($"  <td class=\"text-right\">{product.UnitPrice.ToString("C")}</td>");
                sb.AppendLine($"  <td class=\"text-center\">{(taxIva == null ? 0 : taxIva.Percentage)}</td>");
                sb.AppendLine($"  <td class=\"text-center\">{(taxIva == null ? 0 : taxIva.Amount.ToString("C"))}</td>");
                sb.AppendLine($"  <td class=\"text-center\">{(taxInc == null ? 0 : taxInc.Percentage)}</td>");
                sb.AppendLine($"  <td class=\"text-center\">{(taxInc == null ? 0 : taxInc.Amount.ToString("C"))}</td>");
                sb.AppendLine($"  <td class=\"text-center\">{taxOthers.ToString("C")}</td>");
                sb.AppendLine($"  <td class=\"text-center\">{discount.ToString("C")}</td>");
                sb.AppendLine($"  <td class=\"text-center\">{charge.ToString("C")}</td>");
                sb.AppendLine($"  <td class=\"text-right\">{total.ToString("C")}</td>");
                sb.AppendLine("</tr>");
                
            }

            _template = _template.Replace("{{products}}", sb.ToString());
        }

        private void WithTotals()
        {

            var subtotal = _invoice.Products.Sum(x => (x.Quantity * x.UnitPrice));
            var IVA = _invoice.Products.ToArray().SelectMany(p => p.Taxes).Where(t => t.TypeTax.Code == TypeTaxStatic.IVA).Sum(t => t.Amount);
            var INC = _invoice.Products.ToArray().SelectMany(p => p.Taxes).Where(t => t.TypeTax.Code == TypeTaxStatic.INC).Sum(t => t.Amount);
            var othersTax = _invoice.Products.ToArray().SelectMany(p => p.Taxes).Where(t => t.TypeTax.Code != TypeTaxStatic.IVA && t.TypeTax.Code != TypeTaxStatic.INC).Sum(t => t.Amount);
            var discount = _invoice.Products.ToArray().SelectMany(p => p.Discounts).Sum(d => d.Amount);
            var charge = _invoice.Products.ToArray().SelectMany(p => p.Charges).Sum(c => c.Amount);
            var total = subtotal + IVA + INC + othersTax + charge - discount;

            _template = _template
                    .Replace("{{subtotal}}", subtotal.ToString("C"))
                    .Replace("{{total_iva}}", (IVA == null ? 0 : IVA).ToString("C"))
                    .Replace("{{total_inc}}", (INC == null ? 0 : INC).ToString("C"))
                    .Replace("{{total_others_tax}}", (othersTax == null ? 0 : othersTax).ToString("C"))
                    .Replace("{{total_charge}}", (charge == null ? 0 : charge).ToString("C"))
                    .Replace("{{total_discount}}", (discount == null ? 0 : discount).ToString("C"))
                    .Replace("{{total_invoice}}", total.ToString("C"))
                    .Replace("{{amount_in_letters}}", AmountToLetters(total, "COP"));
        }

        private void WithQR()
        {
            _template = _template
                    .Replace("{{qr_image_url}}", _invoice.QRBase64);
        }

        private void CreateResolutionText() {

            var ret = 
                "Resolución número " + _invoice.Business.NumberRange.ResolutionNumber  +
                " autorizada el " + _invoice.Business.NumberRange.ResolutionDate +
                " desde " + _invoice.Business.NumberRange.Prefix + _invoice.Business.NumberRange.StartNumber + 
                " hasta " + _invoice.Business.NumberRange.Prefix + _invoice.Business.NumberRange.EndNumber;

            _template = _template
                   .Replace("{{text_resolution}}", ret);



        }
    }
}
