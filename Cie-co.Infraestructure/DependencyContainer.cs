using Cie_co.Aplication.Builders;
using Cie_co.Aplication.BuildPDFs;
using Cie_co.Aplication.Log;
using Cie_co.Aplication.Persistence.Repositories;
using Cie_co.Aplication.Persistence.UnitOfWork;
using Cie_co.Aplication.Security;
using Cie_co.Aplication.ServicesWeb;
using Cie_co.Infraestructure.BuildPDFs;
using Cie_co.Infraestructure.Log;
using Cie_co.Infraestructure.Persistence.Contexts;
using Cie_co.Infraestructure.Persistence.Repositories;
using Cie_co.Infraestructure.Persistence.UnitOfWork;
using Cie_co.Infraestructure.Security;
using Cie_co.Infraestructure.ServicesWeb.DianServiceWeb;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cie_co.Infraestructure
{
    public static class DependencyContainer
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            // Registrar DbContext con Postgres
            services.AddDbContext<CieCoContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("CiecoDb"),
                     npgsqlOptions =>
                     {
                         npgsqlOptions.EnableRetryOnFailure(
                             maxRetryCount: 5,
                             maxRetryDelay: TimeSpan.FromSeconds(10),
                             errorCodesToAdd: null);
                     }
                    )
                );

            // Registrar Repositorios            
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IBusinessRepository, BusinessRepository>();
            services.AddScoped<ICountryRepository, CountryRepository>();
            services.AddScoped<ICityRepository, CityRepository>();
            services.AddScoped<IStateRepository, StateRepository>();
            services.AddScoped<ITypeContributorRepository, TypeContributorRepository>();
            services.AddScoped<ITypeFiscalResponsibilityRepository, TypeFiscalResponsibilityRepository>();
            services.AddScoped<ITypeTaxRegimeRepository, TypeTaxRegimeRepository>();
            services.AddScoped<ITypeCodeActualPriceRepository, TypeCodeActualPriceRepository>();
            services.AddScoped<ITypeDetailedChargeRepository, TypeDetailedChargeRepository>();
            services.AddScoped<ITypeDiscountRepository, TypeDiscountRepository>();
            services.AddScoped<ITypeDocumentRepository, TypeDocumentRepository>();
            services.AddScoped<ITypeFormPaymentRepository, TypeFormPaymentRepository>();
            services.AddScoped<ITypeIdentificationRepository, TypeIdentificationRepository>();
            services.AddScoped<ITypePaymentMethodRepository, TypePaymentMethodRepository>();
            services.AddScoped<ITypeTaxRepository, TypeTaxRepository>();
            services.AddScoped<ITypeOfEnvironmentRepository, TypeOfEnvironmentRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<ITypeOperationInvoiceRepository, TypeOperationInvoiceRepository>();
            services.AddScoped<ITypeCurrencyRepository, TypeCurrencyRepository>();
            services.AddScoped<ITypeMeasureRepository, TypeMeasureRepository>();
            services.AddScoped<ITypeProductCodeRepository, TypeProductCodeRepository>();
            services.AddScoped<IDocumentRepository, DocumentRepository>();
            services.AddScoped<IDocumentDetailRepository, DocumentDetailRepository>();
            services.AddScoped<IDocumentDetailDiscountRepository, DocumentDetailDiscountRepository>();
            services.AddScoped<IDocumentDetailChargeRepository, DocumentDetailChargeRepository>();
            services.AddScoped<IDocumentDetailTaxRepository, DocumentDetailTaxRepository>();
            services.AddScoped<IDocumentResponseDianRepository, DocumentResponseDianRepository>();
            services.AddScoped<IDocumentPDFRepository, DocumentPDFRepository>();
            services.AddScoped<IDocumentXmlRepository, DocumentXmlRepository>();
            services.AddScoped<IDocumentDiscountRepository, DocumentDiscountRepository>();
            services.AddScoped<IDocumentTaxRepository, DocumentTaxRepository>();
            services.AddScoped<IDocumentChargeRepository, DocumentChargeRepository>();
            services.AddScoped<IConceptCreditNoteRepository, ConceptCreditNoteRepository>();

            // UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ISaveInvoiceUnitOfWork, SaveInvoiceUnitOfWork>();
            services.AddScoped<ISaveCreditNoteUnitOfWork, SaveCreditNoteUnitOfWork>();


            services.AddScoped<IElectronicSignature, ElectronicSignature>();
            services.AddScoped<ICustomerServiceDian, CustomerServiceDian>();
            services.AddScoped<ISalesInvoicePdfBuilder, SalesInvoicePdfBuilder>();

            var aesConfig = configuration.GetSection("Aes");
            services.AddScoped<IAesEncryption>(provider =>
                          new AesEncryption(aesConfig["Key"], aesConfig["IV"]));

            //log
            services.AddScoped(typeof(ILogAplication<>), typeof(LogAplication<>));
            services.AddScoped<LogBuffer>();

            return services;
        }
    }
}
