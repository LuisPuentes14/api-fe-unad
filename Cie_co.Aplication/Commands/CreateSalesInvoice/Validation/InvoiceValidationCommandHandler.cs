using Cie_co.Aplication.DTOs.Input;
using Cie_co.Aplication.Persistence.Repositories;
using Cie_co.Aplication.Security;
using Cie_co.Aplication.ServicesWeb;
using Cie_co.Aplication.Statics;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Commands.CreateSalesInvoice.Validation
{
    public class InvoiceValidationCommandHandler : IRequestHandler<InvoiceValidationCommand>
    {
      
        private readonly ICountryRepository _countryRepository;
        private readonly IStateRepository _stateRepository;
        private readonly ICityRepository _cityRepository;
        private readonly ITypeContributorRepository _typeContributorRepository;
        private readonly ITypeDocumentRepository _typeDocumentRepository;
        private readonly ITypeTaxRegimeRepository _typeTaxRegimeRepository;
        private readonly ITypeIdentificationRepository _typeIdentificationRepository;
        private readonly ITypeFiscalResponsibilityRepository _typeFiscalResponsibilityRepository;
        private readonly ITypeMeasureRepository _typeMeasureRepository;
        private readonly ITypeCodeActualPriceRepository _typeCodeActualPriceRepository;
        private readonly ITypeTaxRepository _typeTaxRepository;
        private readonly ITypeDetailedChargeRepository _typeDetailedChargeRepository;
        private readonly ITypeDiscountRepository _typeDiscountRepository;
        private readonly ITypeFormPaymentRepository _typeFormPaymentRepository;
        private readonly ITypePaymentMethodRepository _typePaymentMethodRepository;
        private readonly ITypeOfEnvironmentRepository _typeOfEnvironmentRepository;
        private readonly ITypeOperationInvoiceRepository _typeOperationInvoiceRepository;
        private readonly ITypeCurrencyRepository _typeCurrencyRepository;
        private readonly ITypeProductCodeRepository _typeProductCodeRepository;
        private readonly IElectronicSignature _electronicSignature;
        private readonly ICustomerServiceDian _customerServiceDian;

        public InvoiceValidationCommandHandler(
            IBusinessRepository businessRepository,
            ICustomerRepository customerRepository,
            ICountryRepository countryRepository,
            IStateRepository stateRepository,
            ICityRepository cityRepository,
            ITypeContributorRepository typeContributorRepository,
            ITypeDocumentRepository typeDocumentRepository,
            ITypeTaxRegimeRepository typeTaxRegimeRepository,
            ITypeIdentificationRepository typeIdentificationRepository,
            ITypeFiscalResponsibilityRepository typeFiscalResponsibilityRepository,
            ITypeMeasureRepository typeMeasureRepository,
            ITypeCodeActualPriceRepository typeCodeActualPriceRepository,
            ITypeTaxRepository typeTaxRepository,
            ITypeDetailedChargeRepository typeDetailedChargeRepository,
            ITypeDiscountRepository typeDiscountRepository,
            ITypeOfEnvironmentRepository typeOfEnvironmentRepository,
            ITypeCurrencyRepository typeCurrencyRepository,
            ITypeOperationInvoiceRepository typeOperationInvoiceRepository,
            ITypeFormPaymentRepository typeFormPaymentRepository,
            ITypePaymentMethodRepository typePaymentMethodRepository,
            ITypeProductCodeRepository typeProductCodeRepository,
            IElectronicSignature electronicSignature,
            ICustomerServiceDian customerServiceDian//,
           // IUnitOfWork unitOfWork
            )
        {
  
            _countryRepository = countryRepository;
            _stateRepository = stateRepository;
            _cityRepository = cityRepository;
            _typeContributorRepository = typeContributorRepository;
            _typeDocumentRepository = typeDocumentRepository;
            _typeTaxRegimeRepository = typeTaxRegimeRepository;
            _typeIdentificationRepository = typeIdentificationRepository;
            _typeFiscalResponsibilityRepository = typeFiscalResponsibilityRepository;
            _typeMeasureRepository = typeMeasureRepository;
            _typeCodeActualPriceRepository = typeCodeActualPriceRepository;
            _typeTaxRepository = typeTaxRepository;
            _typeDetailedChargeRepository = typeDetailedChargeRepository;
            _typeDiscountRepository = typeDiscountRepository;
            _typeOfEnvironmentRepository = typeOfEnvironmentRepository;
            _typeCurrencyRepository = typeCurrencyRepository;
            _typeOperationInvoiceRepository = typeOperationInvoiceRepository;
            _typeFormPaymentRepository = typeFormPaymentRepository;
            _typePaymentMethodRepository = typePaymentMethodRepository;
            _typeProductCodeRepository = typeProductCodeRepository;
            _electronicSignature = electronicSignature;
            _customerServiceDian = customerServiceDian;           
        }

        public async Task Handle(InvoiceValidationCommand request, CancellationToken cancellationToken)
        {
            var invoice = request.InvoiceDTO;

            await ValidateBusinessAsync(invoice.Business);
            await ValidateCustomerAsync(invoice.Customer);
            await ValidateProductsAsync(invoice.Products);
            await ValidatePaymentDeatailsAsync(invoice.PaymentDetails);
        }

        private async Task ValidateBusinessAsync(InvoiceBusinessDTO business)
        {
            business.Country = await ValidateAndGetAsync(_countryRepository.GetByCodeAsync(business.CountryCode), MessagesStatic.COUNTRY_NOT_VALID);
            business.State = await ValidateAndGetAsync(_stateRepository.GetByCodeAsync(business.StateCode), MessagesStatic.STATE_NOT_VALID);
            business.City = await ValidateAndGetAsync(_cityRepository.GetByCodeAsync(business.CityCode), MessagesStatic.CITY_NOT_VALID);
            business.TypeContributor = await ValidateAndGetAsync(_typeContributorRepository.GetByCodeAsync(business.TypeContributorCode), MessagesStatic.TYPE_CONTRIBUTOR_NOT_VALID);
            business.TypeTaxRegime = await ValidateAndGetAsync(_typeTaxRegimeRepository.GetByCodeAsync(business.TypeTaxRegimeCode), MessagesStatic.TYPE_TAX_REGIME_NOT_VALID);
            business.TypeFiscalResponsibility = await ValidateAndGetAsync(_typeFiscalResponsibilityRepository.GetByCodeAsync(business.TypeFiscalResponsibilityCode), MessagesStatic.TYPE_FISCAL_RESPONSIBILITY_NOT_VALID);

            business.NumberRange.TypeDocument = await ValidateAndGetAsync(_typeDocumentRepository.GetByCodeAsync(business.NumberRange.TypeDocumentCode), MessagesStatic.TYPE_DOCUMENT_NOT_VALID);
            business.TypeIdentification = await ValidateAndGetAsync(_typeIdentificationRepository.GetByCodeAsync(business.TypeIdentificationCode), MessagesStatic.TYPE_IDENTIFICATION_NOT_VALID );
            business.TypeEnvironment = await ValidateAndGetAsync(_typeOfEnvironmentRepository.GetByCodeAsync(business.TypeEnvironmentCode), MessagesStatic.TYPE_ENVIRONMENT_NOT_VALID);

        }

        private async Task ValidateCustomerAsync(InvoiceCustomerDTO customer)
        {
            customer.Country = await ValidateAndGetAsync(_countryRepository.GetByCodeAsync(customer.CountryCode), MessagesStatic.COUNTRY_NOT_VALID);
            customer.State = await ValidateAndGetAsync(_stateRepository.GetByCodeAsync(customer.StateCode), MessagesStatic.STATE_NOT_VALID);
            customer.City = await ValidateAndGetAsync(_cityRepository.GetByCodeAsync(customer.CityCode), MessagesStatic.CITY_NOT_VALID);
            customer.TypeIdentification = await ValidateAndGetAsync(_typeIdentificationRepository.GetByCodeAsync(customer.TypeIdentificationCode), MessagesStatic.TYPE_IDENTIFICATION_NOT_VALID);
            customer.TypeContributor = await ValidateAndGetAsync(_typeContributorRepository.GetByCodeAsync(customer.TypeContributorCode), MessagesStatic.TYPE_CONTRIBUTOR_NOT_VALID);
            customer.TypeTaxRegime = await ValidateAndGetAsync(_typeTaxRegimeRepository.GetByCodeAsync(customer.TypeTaxRegimeCode), MessagesStatic.TYPE_TAX_REGIME_NOT_VALID);
            customer.TypeFiscalResponsibility = await ValidateAndGetAsync(_typeFiscalResponsibilityRepository.GetByCodeAsync(customer.TypeFiscalResponsibilityCode), MessagesStatic.TYPE_FISCAL_RESPONSIBILITY_NOT_VALID);

        }

        private async Task ValidateProductsAsync(IEnumerable<InvoiceProductDTO> products)
        {
            foreach (var product in products)
            {
                product.TypeMeasure = await ValidateAndGetAsync(_typeMeasureRepository.GetByCodeAsync(product.TypeMeasureCode), MessagesStatic.TYPE_MEASURE_NOT_VALID);
                product.TypeCodeActualPrice = await ValidateAndGetAsync(_typeCodeActualPriceRepository.GetByCodeAsync(product.TypeCodeActualPriceCode), MessagesStatic.TYPE_ACTUAL_PRICE_NOT_VALID);
                product.TypeProductCode = await ValidateAndGetAsync(_typeProductCodeRepository.GetByCodeAsync(""), MessagesStatic.TYPE_PRODUCT_NOT_VALID);

                foreach (var tax in product.Taxes)
                    tax.TypeTax = await ValidateAndGetAsync(_typeTaxRepository.GetByCodeAsync(tax.TypeTaxCode), MessagesStatic.TYPE_TAX_NOT_VALID);

                foreach (var charge in product.Charges)
                    charge.TypeDetailedCharge = await ValidateAndGetAsync(_typeDetailedChargeRepository.GetByCodeAsync(charge.TypeDetailedChargeCode), MessagesStatic.TYPE_DETAILED_CHARGE_NOT_VALID );

                foreach (var discount in product.Discounts)
                    discount.TypeDiscount = await ValidateAndGetAsync(_typeDiscountRepository.GetByCodeAsync(discount.TypeDiscountCode), MessagesStatic.TYPE_DISCOUNT_NOT_VALID);
            }
        }

        private async Task ValidatePaymentDeatailsAsync(InvoicePaymentDetailsDTO invoicePaymentDetailsDTO)
        {

            var form = await ValidateAndGetAsync(_typeFormPaymentRepository.GetByCodeAsync(invoicePaymentDetailsDTO.FormCode), MessagesStatic.TYPE_PAYMENT_FORM_NOT_VALID);
            var method = await ValidateAndGetAsync(_typePaymentMethodRepository.GetByCodeAsync(invoicePaymentDetailsDTO.MethodCode), MessagesStatic.TYPE_PAYMENT_METHOD_NOT_VALID);

            invoicePaymentDetailsDTO.TypePaymentForm = form;
            invoicePaymentDetailsDTO.TypePaymentMethod = method;


        }


        private static async Task<T> ValidateAndGetAsync<T>(Task<T> entityTask, string errorMessage) where T : class
        {
            var entity = await entityTask;
            if (entity is null)
                throw new ArgumentException(errorMessage);
            return entity;
        }
    }
}
