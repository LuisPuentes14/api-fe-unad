using Cie_co.Aplication.Interfaces;
using Cie_co.Aplication.UseCases;
using Cie_co.Aplication.Utils;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Cie_co.Aplication
{
    public static class DependencyContainer
    {
        public static IServiceCollection AddAplicationServices(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly())); 
        
            services.AddScoped<ICreateSalesInvoiceUseCase, CreateSalesInvoiceUseCase>();
           
            services.AddScoped<PdfBase64Helper>();
         

            services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));

            return services;
        }
    }
}
