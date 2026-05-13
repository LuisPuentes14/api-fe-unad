using System;
using System.Collections.Generic;
using Cie_co.Domain.EntitiesDataBase;
using Microsoft.EntityFrameworkCore;

namespace Cie_co.Infraestructure.Persistence.Contexts;

public partial class CieCoContext : DbContext
{
    public CieCoContext()
    {
    }

    public CieCoContext(DbContextOptions<CieCoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Business> Businesses { get; set; }

    public virtual DbSet<Certificate> Certificates { get; set; }

    public virtual DbSet<DocumentCharge> DocumentCharges { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<DocumentDetail> DocumentDetails { get; set; }

    public virtual DbSet<DocumentDetailCharge> DocumentDetailCharges { get; set; }

    public virtual DbSet<DocumentDetailDiscount> DocumentDetailDiscounts { get; set; }

    public virtual DbSet<DocumentDetailTax> DocumentDetailTaxes { get; set; }

    public virtual DbSet<DocumentDiscount> DocumentDiscounts { get; set; }

    public virtual DbSet<NumberRange> NumberRanges { get; set; }

    public virtual DbSet<DocumentPayment> PaymentInvoices { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<RoleUser> RoleUsers { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<DocumentTax> DocumentTaxes { get; set; }

    public virtual DbSet<TypeContributor> TypeContributors { get; set; }

    public virtual DbSet<TypeDetailedCharge> TypeDetailedCharges { get; set; }

    public virtual DbSet<TypeDiscount> TypeDiscounts { get; set; }

    public virtual DbSet<TypeDocument> TypeDocuments { get; set; }

    public virtual DbSet<TypeFiscalResponsibility> TypeFiscalResponsibilities { get; set; }

    public virtual DbSet<TypeFormPayment> TypeFormPayments { get; set; }

    public virtual DbSet<TypeIdentification> TypeIdentifications { get; set; }

    public virtual DbSet<TypeMeasure> TypeMeasures { get; set; }

    public virtual DbSet<TypeOfEnvironment> TypeOfEnvironments { get; set; }

    public virtual DbSet<TypePaymentMethod> TypePaymentMethods { get; set; }

    public virtual DbSet<TypeTax> TypeTaxes { get; set; }

    public virtual DbSet<TypeTaxRegime> TypeTaxRegimes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<WebModule> WebModules { get; set; }

    public virtual DbSet<TypeOperationInvoice> TypeOperationInvoices { get; set; }

    public virtual DbSet<TypeCurrency> TypeCurrencies { get; set; }

    public virtual DbSet<DeliveryCondition> DeliveryConditions { get; set; }

    public virtual DbSet<TypeCodeActualPrice> TypeCodeActualPrices { get; set; }

    public virtual DbSet<TypeProductCode> TypeProductCodes { get; set; }

    public virtual DbSet<DocumentResponseDian> ResponseDianInvoices { get; set; }

    public virtual DbSet<DocumentPDF> DocumentPDFs { get; set; }

    public virtual DbSet<DocumentXml> DocumentXmls { get; set; }

    public virtual DbSet<ConceptCreditNote> ConceptCreditNotes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }     

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Business>(entity =>
        {
            entity.HasKey(e => e.IdBusiness).HasName("business_pkey");

            entity.ToTable("business");

            entity.Property(e => e.IdBusiness).HasColumnName("id_business");
            entity.Property(e => e.Address)
                .HasMaxLength(100)
                .HasColumnName("address");
            entity.Property(e => e.BusinessName)
                .HasMaxLength(100)
                .HasColumnName("business_name");
            entity.Property(e => e.CommercialRegistration)
                .HasMaxLength(255)
                .HasDefaultValueSql("'00000-00'::character varying")
                .HasColumnName("commercial_registration");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.CurrencySymbol)
                .HasMaxLength(5)
                .HasColumnName("currency_symbol");
            entity.Property(e => e.Email)
                .HasMaxLength(30)
                .HasColumnName("email");
            entity.Property(e => e.IdCity).HasColumnName("id_city");
            entity.Property(e => e.IdCountry).HasColumnName("id_country");
            entity.Property(e => e.IdState).HasColumnName("id_state");
            entity.Property(e => e.IdTypeContributor).HasColumnName("id_type_contributor");
            entity.Property(e => e.IdTypeEnvironment).HasColumnName("id_type_environment");
            entity.Property(e => e.IdTypeFiscalResponsibility).HasColumnName("id_type_fiscal_responsibility");
            entity.Property(e => e.IdTypeIdentification).HasColumnName("id_type_identification");
            entity.Property(e => e.IdTypeTaxRegime).HasColumnName("id_type_tax_regime");
            entity.Property(e => e.IdentificationSoftware)
                .HasMaxLength(255)
                .HasColumnName("identification_software");
            entity.Property(e => e.LogoName)
                .HasMaxLength(100)
                .HasColumnName("logo_name");
            entity.Property(e => e.LogoUrl)
                .HasMaxLength(200)
                .HasColumnName("logo_url");
            entity.Property(e => e.Phone)
                .HasMaxLength(10)
                .HasColumnName("phone");
            entity.Property(e => e.PinSoftware)
                .HasMaxLength(255)
                .HasColumnName("pin_software");
            entity.Property(e => e.TestSetIdentifier)
               .HasMaxLength(255)
               .HasColumnName("test_set_indentifier");
            entity.Property(e => e.TaxId)
                .HasMaxLength(20)
                .HasColumnName("tax_id");
            entity.Property(e => e.UpdateBy)
                .HasMaxLength(255)
                .HasColumnName("update_by");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("update_date");

            entity.HasOne(d => d.IdCityNavigation).WithMany(p => p.Businesses)
                .HasForeignKey(d => d.IdCity)
                .HasConstraintName("business_id_city_fkey");

            entity.HasOne(d => d.IdCountryNavigation).WithMany(p => p.Businesses)
                .HasForeignKey(d => d.IdCountry)
                .HasConstraintName("business_id_country_fkey");

            entity.HasOne(d => d.IdStateNavigation).WithMany(p => p.Businesses)
                .HasForeignKey(d => d.IdState)
                .HasConstraintName("business_id_state_fkey");

            entity.HasOne(d => d.IdTypeContributorNavigation).WithMany(p => p.Businesses)
                .HasForeignKey(d => d.IdTypeContributor)
                .HasConstraintName("business_id_type_contributor_fkey");

            entity.HasOne(d => d.IdTypeEnvironmentNavigation).WithMany(p => p.Businesses)
                .HasForeignKey(d => d.IdTypeEnvironment)
                .HasConstraintName("business_id_type_environment_fkey");

            entity.HasOne(d => d.IdTypeFiscalResponsibilityNavigation).WithMany(p => p.Businesses)
                .HasForeignKey(d => d.IdTypeFiscalResponsibility)
                .HasConstraintName("business_id_type_fiscal_responsibility_fkey");

            entity.HasOne(d => d.IdTypeIdentificationNavigation).WithMany(p => p.Businesses)
                .HasForeignKey(d => d.IdTypeIdentification)
                .HasConstraintName("business_id_type_identification_fkey");

            entity.HasOne(d => d.IdTypeTaxRegimeNavigation).WithMany(p => p.Businesses)
                .HasForeignKey(d => d.IdTypeTaxRegime)
                .HasConstraintName("business_id_type_tax_regime_fkey");
        });

        modelBuilder.Entity<Certificate>(entity =>
        {
            entity.HasKey(e => e.IdCertificate).HasName("certificate_pkey");

            entity.ToTable("certificate");

            entity.Property(e => e.IdCertificate).HasColumnName("id_certificate");
            entity.Property(e => e.Certificate1).HasColumnName("certificate");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.EndDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("end_date");
            entity.Property(e => e.IdBusiness).HasColumnName("id_business");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.StartDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("start_date");
            entity.Property(e => e.UpdateBy)
                .HasMaxLength(255)
                .HasColumnName("update_by");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("update_date");

            entity.HasOne(d => d.IdBusinessNavigation).WithMany(p => p.Certificates)
                .HasForeignKey(d => d.IdBusiness)
                .HasConstraintName("certificate_id_business_fkey");
        });

        modelBuilder.Entity<DocumentCharge>(entity =>
        {
            entity.HasKey(e => e.IdDocumentCharge).HasName("document_charge_pkey");

            entity.ToTable("document_charge");

            entity.Property(e => e.IdDocumentCharge).HasColumnName("id_document_charge");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.ChargeBase)
                .HasPrecision(10, 2)
                .HasColumnName("charge_base");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.IdDocument).HasColumnName("id_document");
            entity.Property(e => e.IdTypeDetailedCharge).HasColumnName("id_type_detailed_charge");
            entity.Property(e => e.Percentage)
                .HasPrecision(10, 2)
                .HasColumnName("percentage");

            entity.HasOne(d => d.IdDocumentNavigation).WithMany(p => p.DocumentCharges)
                .HasForeignKey(d => d.IdDocument)
                .HasConstraintName("charge_document_id_document_fkey");

            entity.HasOne(d => d.IdTypeDetailedChargeNavigation).WithMany(p => p.DocumentCharges)
                .HasForeignKey(d => d.IdTypeDetailedCharge)
                .HasConstraintName("charge_document_id_type_detailed_charge_fkey");
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.IdCity).HasName("city_pkey");

            entity.ToTable("city");

            entity.HasIndex(e => new { e.Code, e.Name }, "city_code_name_key").IsUnique();

            entity.Property(e => e.IdCity).HasColumnName("id_city");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.IdState).HasColumnName("id_state");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.IdCountry).HasName("country_pkey");

            entity.ToTable("country");

            entity.HasIndex(e => new { e.Code, e.Name }, "country_code_name_key").IsUnique();

            entity.Property(e => e.IdCountry).HasColumnName("id_country");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.IdCustomer).HasName("customer_pkey");

            entity.ToTable("customer");

            entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .HasColumnName("address");
            entity.Property(e => e.CommercialRegistration)
                .HasMaxLength(255)
                .HasDefaultValueSql("'00000-00'::character varying")
                .HasColumnName("commercial_registration");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.Dni)
                .HasMaxLength(255)
                .HasColumnName("dni");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.IdBusiness).HasColumnName("id_business");
            entity.Property(e => e.IdCity).HasColumnName("id_city");
            entity.Property(e => e.IdCountry).HasColumnName("id_country");
            entity.Property(e => e.IdState).HasColumnName("id_state");
            entity.Property(e => e.IdTypeContributor).HasColumnName("id_type_contributor");
            entity.Property(e => e.IdTypeFiscalResponsibility).HasColumnName("id_type_fiscal_responsibility");
            entity.Property(e => e.IdTypeIdentification).HasColumnName("id_type_identification");
            entity.Property(e => e.IdTypeTaxRegime).HasColumnName("id_type_tax_regime");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.UpdateBy)
                .HasMaxLength(255)
                .HasColumnName("update_by");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("update_date");

            entity.HasOne(d => d.IdBusinessNavigation).WithMany(p => p.Customers)
                .HasForeignKey(d => d.IdBusiness)
                .HasConstraintName("customer_id_business_fkey");

            entity.HasOne(d => d.IdCityNavigation).WithMany(p => p.Customers)
                .HasForeignKey(d => d.IdCity)
                .HasConstraintName("customer_id_city_fkey");

            entity.HasOne(d => d.IdCountryNavigation).WithMany(p => p.Customers)
                .HasForeignKey(d => d.IdCountry)
                .HasConstraintName("customer_id_country_fkey");

            entity.HasOne(d => d.IdStateNavigation).WithMany(p => p.Customers)
                .HasForeignKey(d => d.IdState)
                .HasConstraintName("customer_id_state_fkey");

            entity.HasOne(d => d.IdTypeContributorNavigation).WithMany(p => p.Customers)
                .HasForeignKey(d => d.IdTypeContributor)
                .HasConstraintName("customer_id_type_contributor_fkey");

            entity.HasOne(d => d.IdTypeFiscalResponsibilityNavigation).WithMany(p => p.Customers)
                .HasForeignKey(d => d.IdTypeFiscalResponsibility)
                .HasConstraintName("customer_id_type_fiscal_responsibility_fkey");

            entity.HasOne(d => d.IdTypeIdentificationNavigation).WithMany(p => p.Customers)
                .HasForeignKey(d => d.IdTypeIdentification)
                .HasConstraintName("customer_id_type_identification_fkey");

            entity.HasOne(d => d.IdTypeTaxRegimeNavigation).WithMany(p => p.Customers)
                .HasForeignKey(d => d.IdTypeTaxRegime)
                .HasConstraintName("customer_id_type_tax_regime_fkey");
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.IdDocument).HasName("document_pkey");

            entity.ToTable("document");

            entity.Property(e => e.IdDocument).HasColumnName("id_document");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.CufeCude)
                .HasMaxLength(255)
                .HasColumnName("cufe_cude");
            entity.Property(e => e.IdBusiness).HasColumnName("id_business");
            entity.Property(e => e.IdClient).HasColumnName("id_client");
            entity.Property(e => e.IdTypeDocument).HasColumnName("id_type_document");
            entity.Property(e => e.Number)
                .HasMaxLength(255)
                .HasColumnName("number");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("login");
            entity.Property(e => e.Note)
                .HasDefaultValueSql("''::text")
                .HasColumnName("note");
            entity.Property(e => e.PaidAmount)
                .HasPrecision(10, 2)
                .HasColumnName("paid_amount");
            entity.Property(e => e.RegistrationDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("registration_date");
            entity.Property(e => e.IdConceptCreditNote).HasColumnName("id_concept_credit_note");
            entity.Property(e => e.IdDocumentReference).HasColumnName("id_document_reference");
            entity.Property(e => e.UUIDSecurityAlgorithm).HasColumnName("UUID_security_algorithm");
            entity.Property(e => e.ExpirationDate).HasColumnType("timestamp with time zone").HasColumnName("expiration_date");


            entity.HasOne(d => d.IdTypeDocumentNavigation).WithMany(p => p.Documents)
                .HasForeignKey(d => d.IdTypeDocument)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("document_id_type_document_fkey");

            entity.HasOne(d => d.IdConceptCreditNoteNavigation).WithMany(p => p.Documents)
               .HasForeignKey(d => d.IdConceptCreditNote)
               .OnDelete(DeleteBehavior.ClientSetNull)
               .HasConstraintName("document_id_concept_credit_note_fkey");

            entity.HasOne(d => d.IdDocumentNavigation).WithMany(p => p.Documents)
               .HasForeignKey(d => d.IdDocumentReference)
               .OnDelete(DeleteBehavior.ClientSetNull)
               .HasConstraintName("document_id_document_reference_fkey");

            entity.HasOne(d => d.IdBusinessNavigation).WithMany(p => p.Documents)
              .HasForeignKey(d => d.IdBusiness)
              .OnDelete(DeleteBehavior.ClientSetNull)
              .HasConstraintName("document_id_business_fkey");

            entity.HasOne(d => d.IdCustomerNavigation).WithMany(p => p.Documents)
              .HasForeignKey(d => d.IdClient)
              .OnDelete(DeleteBehavior.ClientSetNull)
              .HasConstraintName("document_id_cliente_fkey");
        });

        modelBuilder.Entity<DocumentDetail>(entity =>
        {
            entity.HasKey(e => e.IdDocumentDetail).HasName("document_detail_pkey");

            entity.ToTable("document_detail");

            entity.Property(e => e.IdDocumentDetail).HasColumnName("id_document_detail");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.IdDocument).HasColumnName("id_document");
            entity.Property(e => e.IdTypeMeasure).HasColumnName("id_type_measure");
            entity.Property(e => e.ProductBrand)
                .HasMaxLength(50)
                .HasDefaultValueSql("'UNKNOW_BRAND'::character varying")
                .HasColumnName("product_brand");
            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .HasColumnName("product_code");
            entity.Property(e => e.ProductDescription).HasColumnName("product_description");
            entity.Property(e => e.ProductModel)
                .HasMaxLength(50)
                .HasDefaultValueSql("'UNKNOW_MODEL'::character varying")
                .HasColumnName("product_model");
            entity.Property(e => e.ProductName).HasColumnName("product_name");
            entity.Property(e => e.Quantity)
                .HasPrecision(12, 2)
                .HasColumnName("quantity");
            entity.Property(e => e.TotalTaxes)
                .HasPrecision(10, 2)
                .HasColumnName("total_taxes");
            entity.Property(e => e.TotalCharges)
                .HasPrecision(10, 2)
                .HasColumnName("total_charges");
            entity.Property(e => e.TotalDiscounts)
                .HasPrecision(10, 2)
                .HasColumnName("total_discounts");
            entity.Property(e => e.TotalPrice)
                .HasPrecision(10, 2)
                .HasColumnName("total_price");

            entity.Property(e => e.UnitPrice).HasColumnName("unit_price");

            entity.Property(e => e.ActuaUnitPrice)
                .HasPrecision(10, 2)
                .HasColumnName("actual_unit_price");

            entity.Property(e => e.IdTypeCodeActualPrice)
                .HasColumnName("Id_type_code_actual_price");

            entity.Property(e => e.Annotation)
               .HasMaxLength(255)
               .HasColumnName("annotation");

            entity.Property(e => e.NitMandante)
                .HasMaxLength(255)
                .HasColumnName("nit_mandante");

            entity.Property(e => e.IdTypeProductCode)
               .HasColumnName("id_type_product_code");


            entity.HasOne(d => d.IdDocumentNavigation).WithMany(p => p.InvoiceDetails)
                .HasForeignKey(d => d.IdDocument)
                .HasConstraintName("document_detail_id_document_fkey");

            entity.HasOne(d => d.IdTypeMeasureNavigation).WithMany(p => p.InvoiceDetails)
                .HasForeignKey(d => d.IdTypeMeasure)
                .HasConstraintName("document_detail_id_type_measure_fkey");

            entity.HasOne(d => d.IdTypeCodeActualPriceNavigation).WithMany(p => p.InvoiceDetails)
               .HasForeignKey(d => d.IdTypeCodeActualPrice)
               .HasConstraintName("document_detail_id_type_code_actual_price_fkey");

            entity.HasOne(d => d.IdTypeProductCodeNavigation).WithMany(p => p.InvoiceDetails)
              .HasForeignKey(d => d.IdTypeProductCode)
              .HasConstraintName("document_detail_id_type_product_code_fkey");
        });

        modelBuilder.Entity<DocumentDetailCharge>(entity =>
        {
            entity.HasKey(e => e.IdDocumentDetailCharge).HasName("document_detail_charge_pkey");

            entity.ToTable("document_detail_charge");

            entity.Property(e => e.IdDocumentDetailCharge).HasColumnName("id_document_detail_charge");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.ChargeBase)
                .HasPrecision(10, 2)
                .HasColumnName("charge_base");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.IdDocumentDetail).HasColumnName("id_document_detail");
            entity.Property(e => e.IdTypeDetailedCharge).HasColumnName("id_type_detailed_charge");
            entity.Property(e => e.Percentage)
                .HasPrecision(10, 2)
                .HasColumnName("percentage");

            entity.HasOne(d => d.IdDocumentDetailNavigation).WithMany(p => p.DocumentDetailCharges)
                .HasForeignKey(d => d.IdDocumentDetail)
                .HasConstraintName("document_detail_charge_id_document_detail_fkey");

            entity.HasOne(d => d.IdTypeDetailedChargeNavigation).WithMany(p => p.DocumentDetailCharges)
                .HasForeignKey(d => d.IdTypeDetailedCharge)
                .HasConstraintName("document_detail_charge_id_type_detailed_charge_fkey");
        });

        modelBuilder.Entity<DocumentDetailDiscount>(entity =>
        {
            entity.HasKey(e => e.IdDocumentDetailDiscount).HasName("document_detail_discount_pkey");

            entity.ToTable("document_detail_discount");

            entity.Property(e => e.IdDocumentDetailDiscount).HasColumnName("id_document_detail_discount");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.DiscountBase)
                .HasPrecision(10, 2)
                .HasColumnName("discount_base");
            entity.Property(e => e.IdDocumentDetail).HasColumnName("id_document_detail");
            entity.Property(e => e.IdTypeDiscount).HasColumnName("id_type_discount");
            entity.Property(e => e.Percentage)
                .HasPrecision(10, 2)
                .HasColumnName("percentage");

            entity.HasOne(d => d.IdDocumentDetailNavigation).WithMany(p => p.DocumentDetailDiscounts)
                .HasForeignKey(d => d.IdDocumentDetail)
                .HasConstraintName("document_detail_discount_id_document_detail_fkey");

            entity.HasOne(d => d.IdTypeDiscountNavigation).WithMany(p => p.InvoiceDetailDiscounts)
                .HasForeignKey(d => d.IdTypeDiscount)
                .HasConstraintName("document_detail_discount_id_type_discount_fkey");
        });

        modelBuilder.Entity<DocumentDetailTax>(entity =>
        {
            entity.HasKey(e => e.IdDocumentDetailTax).HasName("document_detail_tax_pkey");

            entity.ToTable("document_detail_tax");

            entity.Property(e => e.IdDocumentDetailTax).HasColumnName("id_document_detail_tax");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.IdDocumentDetail).HasColumnName("id_document_detail");
            entity.Property(e => e.IdTypeTax).HasColumnName("id_type_tax");
            entity.Property(e => e.Percentage)
                .HasPrecision(10, 2)
                .HasColumnName("percentage");
            entity.Property(e => e.TaxBase)
                .HasPrecision(10, 2)
                .HasColumnName("tax_base");

            entity.Property(e => e.PerUnit)
               .HasPrecision(10, 2)
               .HasColumnName("per_unit");

            entity.HasOne(d => d.IdDocumentDetailNavigation).WithMany(p => p.DocumentDetailTaxes)
                .HasForeignKey(d => d.IdDocumentDetail)
                .HasConstraintName("document_detail_tax_id_document_detail_fkey");

            entity.HasOne(d => d.IdTypeTaxNavigation).WithMany(p => p.InvoiceDetailTaxes)
                .HasForeignKey(d => d.IdTypeTax)
                .HasConstraintName("document_detail_tax_id_type_tax_fkey");
        });

        modelBuilder.Entity<DocumentDiscount>(entity =>
        {
            entity.HasKey(e => e.IdDocumentDiscount).HasName("document_discount_pkey");

            entity.ToTable("document_discount");

            entity.Property(e => e.IdDocumentDiscount).HasColumnName("id_document_discount");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.DiscountBase)
                .HasPrecision(10, 2)
                .HasColumnName("discount_base");
            entity.Property(e => e.IdDocument).HasColumnName("id_document");
            entity.Property(e => e.IdTypeDiscount).HasColumnName("id_type_discount");
            entity.Property(e => e.Percentage)
                .HasPrecision(10, 2)
                .HasColumnName("percentage");
            entity.Property(e => e.Reason)
                .HasMaxLength(255)
                .HasColumnName("reason");

            entity.HasOne(d => d.IdDocumentNavigation).WithMany(p => p.InvoiceDiscounts)
                .HasForeignKey(d => d.IdDocument)
                .HasConstraintName("document_discount_id_document_fkey");

            entity.HasOne(d => d.IdTypeDiscountNavigation).WithMany(p => p.InvoiceDiscounts)
                .HasForeignKey(d => d.IdTypeDiscount)
                .HasConstraintName("document_discount_id_type_discount_fkey");
        });

        modelBuilder.Entity<NumberRange>(entity =>
        {
            entity.HasKey(e => e.IdNumberRange).HasName("number_range_pkey");

            entity.ToTable("number_range");

            entity.Property(e => e.IdNumberRange).HasColumnName("id_number_range");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CurrentNumber)
                .HasDefaultValue(0L)
                .HasColumnName("current_number");
            entity.Property(e => e.EndDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("end_date");
            entity.Property(e => e.EndNumber)
                .HasDefaultValue(0L)
                .HasColumnName("end_number");
            entity.Property(e => e.IdBusiness).HasColumnName("id_business");
            entity.Property(e => e.IdTypeDocument).HasColumnName("id_type_document");
            entity.Property(e => e.Prefix)
                .HasMaxLength(10)
                .HasColumnName("prefix");
            entity.Property(e => e.RegisterDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("register_date");
            entity.Property(e => e.ResolutionDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("resolution_date");
            entity.Property(e => e.ResolutionNumber)
                .HasMaxLength(255)
                .HasColumnName("resolution_number");
            entity.Property(e => e.StartDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("start_date");
            entity.Property(e => e.StartNumber)
                .HasDefaultValue(0L)
                .HasColumnName("start_number");
            entity.Property(e => e.TechnicalKey)
                .HasMaxLength(50)
                .HasColumnName("technical_key");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(255)
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");

            entity.HasOne(d => d.IdBusinessNavigation).WithMany(p => p.NumberRanges)
                .HasForeignKey(d => d.IdBusiness)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("number_range_id_business_fkey");

            entity.HasOne(d => d.IdTypeDocumentNavigation).WithMany(p => p.NumberRanges)
                .HasForeignKey(d => d.IdTypeDocument)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("number_range_id_type_document_fkey");
        });

        modelBuilder.Entity<DocumentPayment>(entity =>
        {
            entity.HasKey(e => e.IdDocumentPayment).HasName("document_payment_pkey");

            entity.ToTable("document_payment");

            entity.Property(e => e.IdDocumentPayment).HasColumnName("id_document_payment");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.IdDocument).HasColumnName("id_document");
            entity.Property(e => e.IdTypeFormPayment).HasColumnName("id_type_form_payment");
            entity.Property(e => e.IdTypePaymentMethods).HasColumnName("id_type_payment_methods");
            entity.Property(e => e.PaidAmount)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("paid_amount");
            entity.Property(e => e.Identifier)
               .HasMaxLength(255)
               .HasColumnName("identifier");

            entity.HasOne(d => d.IdDocumentNavigation).WithMany(p => p.PaymentInvoices)
                .HasForeignKey(d => d.IdDocument)
                .HasConstraintName("payment_document_id_document_fkey");

            entity.HasOne(d => d.IdTypeFormPaymentNavigation).WithMany(p => p.PaymentInvoices)
                .HasForeignKey(d => d.IdTypeFormPayment)
                .HasConstraintName("payment_document_id_type_form_payment_fkey");

            entity.HasOne(d => d.IdTypePaymentMethodsNavigation).WithMany(p => p.PaymentInvoices)
                .HasForeignKey(d => d.IdTypePaymentMethods)
                .HasConstraintName("payment_document_id_type_payment_methods_fkey");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.IdPermission).HasName("permission_pkey");

            entity.ToTable("permission");

            entity.HasIndex(e => e.Name, "permission_name_key").IsUnique();

            entity.Property(e => e.IdPermission).HasColumnName("id_permission");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.UpdateBy)
                .HasMaxLength(255)
                .HasColumnName("update_by");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("update_date");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRole).HasName("role_pkey");

            entity.ToTable("role");

            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.IdBusiness).HasColumnName("id_business");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => e.IdRolePermission).HasName("role_permission_pkey");

            entity.ToTable("role_permission");

            entity.HasIndex(e => new { e.IdRole, e.IdPermission, e.IdWebModule }, "role_permission_id_role_id_permission_id_web_module_key").IsUnique();

            entity.Property(e => e.IdRolePermission).HasColumnName("id_role_permission");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.IdPermission).HasColumnName("id_permission");
            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.IdWebModule).HasColumnName("id_web_module");
            entity.Property(e => e.UpdateBy)
                .HasMaxLength(255)
                .HasColumnName("update_by");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("update_date");

            entity.HasOne(d => d.IdPermissionNavigation).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.IdPermission)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("role_permission_id_permission_fkey");

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("role_permission_id_role_fkey");

            entity.HasOne(d => d.IdWebModuleNavigation).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.IdWebModule)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("role_permission_id_web_module_fkey");
        });

        modelBuilder.Entity<RoleUser>(entity =>
        {
            entity.HasKey(e => e.IdRoleUser).HasName("role_user_pkey");

            entity.ToTable("role_user");

            entity.HasIndex(e => new { e.Login, e.IdRole }, "role_user_login_id_role_key").IsUnique();

            entity.Property(e => e.IdRoleUser).HasColumnName("id_role_user");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("login");
            entity.Property(e => e.UpdateBy)
                .HasMaxLength(255)
                .HasColumnName("update_by");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("update_date");

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.RoleUsers)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("role_user_id_role_fkey");

            entity.HasOne(d => d.LoginNavigation).WithMany(p => p.RoleUsers)
                .HasPrincipalKey(p => p.Login)
                .HasForeignKey(d => d.Login)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("role_user_login_fkey");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.IdState).HasName("state_pkey");

            entity.ToTable("state");

            entity.HasIndex(e => new { e.Code, e.Name }, "state_code_name_key").IsUnique();

            entity.Property(e => e.IdState).HasColumnName("id_state");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.IdCountry).HasColumnName("id_country");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<DocumentTax>(entity =>
        {
            entity.HasKey(e => e.IdDocumentTax).HasName("document_tax_pkey");

            entity.ToTable("document_tax");

            entity.Property(e => e.IdDocumentTax).HasColumnName("id_document_tax");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.IdDocument).HasColumnName("id_document");
            entity.Property(e => e.IdTypeTax).HasColumnName("id_type_tax");
            entity.Property(e => e.Percentage)
                .HasPrecision(10, 2)
                .HasColumnName("percentage");
            entity.Property(e => e.TaxBase)
                .HasPrecision(10, 2)
                .HasColumnName("tax_base");
            entity.Property(e => e.PerUnit)
                .HasPrecision(10, 2)
                .HasColumnName("per_unit");
            entity.Property(e => e.IdDocument).HasColumnName("id_document");
            entity.Property(e => e.IdTypeTax).HasColumnName("id_type_tax");

            entity.HasOne(d => d.IdDocumentNavigation).WithMany(p => p.DocumentTaxes)
                .HasForeignKey(d => d.IdDocument)
                .HasConstraintName("tax_document_id_document_fkey");

            entity.HasOne(d => d.IdTypeTaxNavigation).WithMany(p => p.DocumentTaxes)
                .HasForeignKey(d => d.IdTypeTax)
                .HasConstraintName("tax_document_id_tax_document_fkey");
        });

        modelBuilder.Entity<TypeContributor>(entity =>
        {
            entity.HasKey(e => e.IdTypeContributor).HasName("type_contributor_pkey");

            entity.ToTable("type_contributor");

            entity.HasIndex(e => new { e.Code, e.Name }, "type_contributor_code_name_key").IsUnique();

            entity.Property(e => e.IdTypeContributor).HasColumnName("id_type_contributor");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<TypeDetailedCharge>(entity =>
        {
            entity.HasKey(e => e.IdTypeDetailedCharge).HasName("type_detailed_charge_pkey");

            entity.ToTable("type_detailed_charge");

            entity.HasIndex(e => new { e.Code, e.Name }, "type_detailed_charge_code_name_key").IsUnique();

            entity.Property(e => e.IdTypeDetailedCharge).HasColumnName("id_type_detailed_charge");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<TypeDiscount>(entity =>
        {
            entity.HasKey(e => e.IdTypeDiscount).HasName("type_discount_pkey");

            entity.ToTable("type_discount");

            entity.HasIndex(e => new { e.Code, e.Name }, "type_discount_code_name_key").IsUnique();

            entity.Property(e => e.IdTypeDiscount).HasColumnName("id_type_discount");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<TypeDocument>(entity =>
        {
            entity.HasKey(e => e.IdTypeDocument).HasName("type_document_pkey");

            entity.ToTable("type_document");

            entity.HasIndex(e => e.Name, "type_document_name_key").IsUnique();

            entity.Property(e => e.IdTypeDocument).HasColumnName("id_type_document");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<TypeFiscalResponsibility>(entity =>
        {
            entity.HasKey(e => e.IdTypeFiscalResponsibility).HasName("type_fiscal_responsibility_pkey");

            entity.ToTable("type_fiscal_responsibility");

            entity.HasIndex(e => new { e.Code, e.Name }, "type_fiscal_responsibility_code_name_key").IsUnique();

            entity.Property(e => e.IdTypeFiscalResponsibility).HasColumnName("id_type_fiscal_responsibility");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<TypeFormPayment>(entity =>
        {
            entity.HasKey(e => e.IdTypeFormPayment).HasName("type_form_payment_pkey");

            entity.ToTable("type_form_payment");

            entity.HasIndex(e => new { e.Code, e.Name }, "type_form_payment_code_name_key").IsUnique();

            entity.Property(e => e.IdTypeFormPayment).HasColumnName("id_type_form_payment");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<TypeIdentification>(entity =>
        {
            entity.HasKey(e => e.IdTypeIdentification).HasName("type_identification_pkey");

            entity.ToTable("type_identification");

            entity.HasIndex(e => new { e.Code, e.Name }, "type_identification_code_name_key").IsUnique();

            entity.Property(e => e.IdTypeIdentification).HasColumnName("id_type_identification");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<TypeMeasure>(entity =>
        {
            entity.HasKey(e => e.IdTypeMeasure).HasName("type_measure_pkey");

            entity.ToTable("type_measure");

            entity.HasIndex(e => new { e.Code, e.Name }, "type_measure_code_name_key").IsUnique();

            entity.Property(e => e.IdTypeMeasure).HasColumnName("id_type_measure");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<TypeOfEnvironment>(entity =>
        {
            entity.HasKey(e => e.IdTypeEnvironment).HasName("type_of_environment_pkey");

            entity.ToTable("type_of_environment");

            entity.HasIndex(e => new { e.Code, e.Name }, "type_of_environment_code_name_key").IsUnique();

            entity.Property(e => e.IdTypeEnvironment).HasColumnName("id_type_environment");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<TypePaymentMethod>(entity =>
        {
            entity.HasKey(e => e.IdTypePaymentMethods).HasName("type_payment_methods_pkey");

            entity.ToTable("type_payment_methods");

            entity.HasIndex(e => new { e.Code, e.Name }, "type_payment_methods_code_name_key").IsUnique();

            entity.Property(e => e.IdTypePaymentMethods).HasColumnName("id_type_payment_methods");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<TypeTax>(entity =>
        {
            entity.HasKey(e => e.IdTypeTax).HasName("type_tax_pkey");

            entity.ToTable("type_tax");

            entity.HasIndex(e => new { e.Code, e.Name }, "type_tax_code_name_key").IsUnique();

            entity.Property(e => e.IdTypeTax).HasColumnName("id_type_tax");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Percentage)
                .HasPrecision(10, 2)
                .HasColumnName("percentage");
            entity.Property(e => e.IsTaxWithholding)
                .HasColumnName("is_tax_withholding")
                 .HasDefaultValue(true);

        });

        modelBuilder.Entity<TypeTaxRegime>(entity =>
        {
            entity.HasKey(e => e.IdTypeTaxRegime).HasName("type_tax_regime_pkey");

            entity.ToTable("type_tax_regime");

            entity.HasIndex(e => new { e.Code, e.Name }, "type_tax_regime_code_name_key").IsUnique();

            entity.Property(e => e.IdTypeTaxRegime).HasColumnName("id_type_tax_regime");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Login, "users_login_key").IsUnique();

            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.Attempts)
                .HasDefaultValue(0)
                .HasColumnName("attempts");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.DoubleFactorCode)
                .HasMaxLength(100)
                .HasColumnName("double_factor_code");
            entity.Property(e => e.DoubleFactorEnabled)
                .HasDefaultValue(false)
                .HasColumnName("double_factor_enabled");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(50)
                .HasColumnName("full_name");
            entity.Property(e => e.IdBusiness).HasColumnName("id_business");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .HasColumnName("password");
            entity.Property(e => e.PasswordExpirationDate)
                .HasDefaultValueSql("(CURRENT_TIMESTAMP + '3 mons'::interval)")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("password_expiration_date");
            entity.Property(e => e.ResetPassword)
                .HasDefaultValue(true)
                .HasColumnName("reset_password");
            entity.Property(e => e.UpdateBy)
                .HasMaxLength(255)
                .HasColumnName("update_by");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("update_date");
        });

        modelBuilder.Entity<WebModule>(entity =>
        {
            entity.HasKey(e => e.IdWebModule).HasName("web_module_pkey");

            entity.ToTable("web_module");

            entity.Property(e => e.IdWebModule).HasColumnName("id_web_module");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(255)
                .HasColumnName("create_by");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.Description)
                .HasMaxLength(100)
                .HasColumnName("description");
            entity.Property(e => e.Icon)
                .HasMaxLength(100)
                .HasColumnName("icon");
            entity.Property(e => e.IdWebModuleFather).HasColumnName("id_web_module_father");
            entity.Property(e => e.Index).HasColumnName("index");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .HasColumnName("title");
            entity.Property(e => e.UpdateBy)
                .HasMaxLength(255)
                .HasColumnName("update_by");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("update_date");
            entity.Property(e => e.Url)
                .HasMaxLength(100)
                .HasColumnName("url");
        });

        modelBuilder.Entity<TypeOperationInvoice>(entity =>
        {
            entity.HasKey(e => e.IdTypeOperationInvoice).HasName("type_operation_invoice_pkey");

            entity.ToTable("type_operation_invoice");

            entity.HasIndex(e => new { e.Code, e.Name }, "type_operation_invoice_code_name_key").IsUnique();

            entity.Property(e => e.IdTypeOperationInvoice).HasColumnName("id_type_operation_invoice");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.HasData(
                new TypeOperationInvoice { IdTypeOperationInvoice = 1, Code = "10", Name = "ESTANDAR" },
                new TypeOperationInvoice { IdTypeOperationInvoice = 2, Code = "09", Name = "AIU" },
                new TypeOperationInvoice { IdTypeOperationInvoice = 3, Code = "11", Name = "MANDATOS" }
                );
        });

        modelBuilder.Entity<TypeCurrency>(entity =>
        {
            entity.HasKey(e => e.IdTypeCurrency).HasName("type_currency_pkey");

            entity.ToTable("type_currency");

            entity.HasIndex(e => new { e.Code, e.Name }, "type_currency_code_name_key").IsUnique();

            entity.Property(e => e.IdTypeCurrency).HasColumnName("id_type_currency");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.HasData(
                new TypeCurrency { IdTypeCurrency = 1, Code = "COP", Name = "PESO COLOMBIANO" },
                new TypeCurrency { IdTypeCurrency = 2, Code = "USD", Name = "DOLAR" },
                new TypeCurrency { IdTypeCurrency = 3, Code = "EUR", Name = "EURO" }
                );
        });

        modelBuilder.Entity<DeliveryCondition>(entity =>
        {
            entity.HasKey(e => e.IdDeliveryCondition).HasName("delivery_condition_pkey");

            entity.ToTable("delivery_condition");

            entity.HasIndex(e => new { e.Code, e.Name }, "delivery_condition_code_name_key").IsUnique();

            entity.Property(e => e.IdDeliveryCondition).HasColumnName("id_delivery_condition");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.HasData(
                    new DeliveryCondition { IdDeliveryCondition = 1, Code = "CFR", Name = "Costo y flete" },
                    new DeliveryCondition { IdDeliveryCondition = 2, Code = "CIF", Name = "Costo, flete y seguro" },
                    new DeliveryCondition { IdDeliveryCondition = 3, Code = "CIP", Name = "Transporte y seguro pagado" },
                    new DeliveryCondition { IdDeliveryCondition = 4, Code = "CPT", Name = "Transporte pagado" },
                    new DeliveryCondition { IdDeliveryCondition = 5, Code = "DAP", Name = "Entregado en determinado lugar" },
                    new DeliveryCondition { IdDeliveryCondition = 6, Code = "DAT", Name = "Entregado en terminal" },
                    new DeliveryCondition { IdDeliveryCondition = 7, Code = "DDP", Name = "Entregado con aranceles pagados" },
                    new DeliveryCondition { IdDeliveryCondition = 8, Code = "EXW", Name = "EEn tienda" },
                    new DeliveryCondition { IdDeliveryCondition = 9, Code = "FAS", Name = "Gratis junto al barco" },
                    new DeliveryCondition { IdDeliveryCondition = 10, Code = "FCA", Name = "Transportista gratuito" },
                    new DeliveryCondition { IdDeliveryCondition = 11, Code = "FOB", Name = "Gratuito a bordo" }
                );
        });


        modelBuilder.Entity<TypeCodeActualPrice>(entity =>
        {
            entity.HasKey(e => e.IdTypeCodeActualPrice).HasName("type_code_actual_price_pkey");

            entity.ToTable("type_code_actual_price");

            entity.Property(e => e.IdTypeCodeActualPrice).HasColumnName("id_type_code_actual_price");
            entity.Property(e => e.Name)
               .HasMaxLength(100)
               .HasColumnName("name");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");

            entity.HasData(
                    new TypeCodeActualPrice { IdTypeCodeActualPrice = 1, Code = "01", Name = "Valor comercial" },
                    new TypeCodeActualPrice { IdTypeCodeActualPrice = 2, Code = "02", Name = "Valor en inventario" },
                    new TypeCodeActualPrice { IdTypeCodeActualPrice = 3, Code = "03", Name = "Otros" }
                );
        });

        modelBuilder.Entity<TypeProductCode>(entity =>
        {
            entity.HasKey(e => e.IdTypeProductCode).HasName("type_product_code_pkey");

            entity.ToTable("type_product_code");

            entity.Property(e => e.IdTypeProductCode).HasColumnName("id_type_product_code");
            entity.Property(e => e.Identifier)
               .HasMaxLength(100)
               .HasColumnName("identifier");
            entity.Property(e => e.Name)
               .HasMaxLength(100)
               .HasColumnName("name");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");

            entity.HasData(
                    new TypeProductCode { IdTypeProductCode = 1, Identifier = "001", Code = "10", Name = "UNSPSC" },
                    new TypeProductCode { IdTypeProductCode = 2, Identifier = "010", Code = "9", Name = "GTIN" },
                    new TypeProductCode { IdTypeProductCode = 3, Identifier = "020", Code = "195", Name = "Partida Arancelarias" },
                    new TypeProductCode { IdTypeProductCode = 4, Identifier = "999", Code = "", Name = "Estándar de adopción del contribuyente" }
                );
        });

        modelBuilder.Entity<DocumentResponseDian>(entity =>
        {
            entity.HasKey(e => e.IdDocumentResponseDian).HasName("document_response_dian_pkey");

            entity.ToTable("document_response_dian");

            entity.Property(e => e.IdDocumentResponseDian).HasColumnName("id_document_response_dian");
            entity.Property(e => e.IdDocument)
               .HasColumnName("id_document");
            entity.Property(e => e.DianReponse)
               .HasColumnName("dian_response");
            entity.Property(e => e.creatDate)
               .HasDefaultValueSql("CURRENT_TIMESTAMP")
               .HasColumnType("timestamp without time zone")
               .HasColumnName("create_date");

            entity.HasOne(d => d.IdDocumentNavigation).WithMany(p => p.ResponseDianInvoices)
                .HasForeignKey(d => d.IdDocument)
                .HasConstraintName("document_response_dian_id_document_fkey");
        });

        modelBuilder.Entity<DocumentPDF>(entity =>
        {
            entity.HasKey(e => e.IdDocumentPDF).HasName("document_pdf_pkey");

            entity.ToTable("document_pdf");

            entity.Property(e => e.IdDocumentPDF).HasColumnName("id_document_pdf");
            entity.Property(e => e.IdDocument)
               .HasColumnName("id_document");
            entity.Property(e => e.pdfBytes)
               .HasColumnName("pdf_bytes");
            entity.Property(e => e.creatDate)
               .HasDefaultValueSql("CURRENT_TIMESTAMP")
               .HasColumnType("timestamp without time zone")
               .HasColumnName("create_date");

            entity.HasOne(d => d.IdDocumentNavigation).WithMany(p => p.DocumentPDFs)
                .HasForeignKey(d => d.IdDocument)
                .HasConstraintName("document_pdf_id_document_fkey");
        });

        modelBuilder.Entity<DocumentXml>(entity =>
        {
            entity.HasKey(e => e.IdDocumentXml).HasName("document_xml_pkey");

            entity.ToTable("document_xml");

            entity.Property(e => e.IdDocumentXml).HasColumnName("id_document_xml");
            entity.Property(e => e.IdDocument)
               .HasColumnName("id_document");
            entity.Property(e => e.Xml)
               .HasColumnName("xml");
            entity.Property(e => e.creatDate)
               .HasDefaultValueSql("CURRENT_TIMESTAMP")
               .HasColumnType("timestamp without time zone")
               .HasColumnName("create_date");

            entity.HasOne(d => d.IdDocumentNavigation).WithMany(p => p.DocumentXmls)
                .HasForeignKey(d => d.IdDocument)
                .HasConstraintName("document_xml_id_document_fkey");
        });

        modelBuilder.Entity<ConceptCreditNote>(entity =>
        {
            entity.HasKey(e => e.IdConceptCreditNote).HasName("concept_credit_note_pkey");

            entity.ToTable("concept_credit_note");

            entity.HasIndex(e => new { e.Code }, "concept_credit_note_code_key").IsUnique();

            entity.Property(e => e.IdConceptCreditNote).HasColumnName("id_concept_credit_note");
            entity.Property(e => e.Description)
                .HasMaxLength(100)
                .HasColumnName("description");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.HasData(
                    new ConceptCreditNote { IdConceptCreditNote = 1, Code = "1", Description = "Devolución de parte de los bienes; no aceptación de partes del servicio" },
                    new ConceptCreditNote { IdConceptCreditNote = 2, Code = "2", Description = "Anulación de factura electrónica" },
                    new ConceptCreditNote { IdConceptCreditNote = 3, Code = "3", Description = "Rebaja o descuento parcial o total" },
                    new ConceptCreditNote { IdConceptCreditNote = 4, Code = "4", Description = "Ajuste de precio" },
                    new ConceptCreditNote { IdConceptCreditNote = 5, Code = "5", Description = "Otros" }
                );
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
