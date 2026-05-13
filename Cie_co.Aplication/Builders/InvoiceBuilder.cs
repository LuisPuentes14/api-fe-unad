using Cie_co.Aplication.DTOs.Output;
using Cie_co.Aplication.Statics;
using Cie_co.Aplication.Utils;
using Cie_co.Domain.EntitiesDataBase;
using Cie_co.Domain.EntitiesDIAN;
using System.Security.Cryptography;
using System.Text;


namespace Cie_co.Aplication.Builders
{
    public class InvoiceBuilder
    {
        public InvoiceType Invoice { get; private set; }

        public InvoiceBuilder(TypeOfEnvironment typeOfEnvironment, TypeDocument typeDocument, TypeOperationInvoice typeOperationInvoice)
        {
            Invoice = new InvoiceType();
            Invoice.UBLVersionID = new UBLVersionIDType { Value = "UBL 2.1" };
            Invoice.CustomizationID = new CustomizationIDType { Value = typeOperationInvoice.Code };
            Invoice.ProfileID = new ProfileIDType { Value = "DIAN 2.1: Factura Electrónica de Venta" };
            Invoice.ProfileExecutionID = new ProfileExecutionIDType { Value = typeOfEnvironment.Code };
            Invoice.UBLExtensions = new UBLExtensionType[]
            {
                new UBLExtensionType { ExtensionContent = new ExtensionContentType { }  },
                new UBLExtensionType { ExtensionContent = new ExtensionContentType { }  }
            };

            Invoice.InvoiceTypeCode = new InvoiceTypeCodeType { Value = typeDocument.Code };
        }

        public InvoiceBuilder(InvoiceType invoice)
        {
            Invoice = invoice;
        }

        public InvoiceBuilder() { }


        /// <summary>
        /// Define el tipo de operación de la factura (ejemplo: venta, exportación, contingencia).
        /// </summary>
        /// <param name="typeOperationInvoice">
        /// Objeto que contiene el código de la operación según el catálogo de la DIAN.
        /// </param>
        /// <returns>Instancia actual de <see cref="InvoiceBuilder"/> para encadenar métodos.</returns>
        public InvoiceBuilder WithOperation(TypeOperationInvoice typeOperationInvoice)
        {
            Invoice.CustomizationID = new CustomizationIDType { Value = typeOperationInvoice.Code };

            return this;
        }

        /// <summary>
        /// Establece el número de la factura.
        /// </summary>
        /// <param name="number">Número consecutivo de la factura.</param>
        /// <returns>Instancia actual de <see cref="InvoiceBuilder"/> para encadenar métodos.</returns>
        public InvoiceBuilder WithNumber(string number)
        {
            Invoice.ID = new IDType { Value = number };

            return this;
        }

        /// <summary>
        /// Asigna la fecha y hora de emisión de la factura.
        /// </summary>
        /// <param name="date">
        /// Fecha de emisión de la factura.  
        /// La hora se formatea en <c>HH:mm:ss-05:00</c> para zona horaria de Colombia.
        /// </param>
        /// <returns>Instancia actual de <see cref="InvoiceBuilder"/> para encadenar métodos.</returns>
        public InvoiceBuilder WithDate(DateTime date)
        {
            Invoice.IssueDate = new IssueDateType { Value = date };

            Invoice.IssueTime = new IssueTimeType { Value = date.ToString("HH:mm:ss") + "-05:00" };

            return this;
        }

        /// <summary>
        /// Establece la fecha de vencimiento de la factura.
        /// </summary>
        /// <param name="date">Fecha límite de pago de la factura.</param>
        /// <returns>Instancia actual de <see cref="InvoiceBuilder"/> para encadenar métodos.</returns>
        public InvoiceBuilder WithExpiration(DateTime date)
        {
            Invoice.DueDate = new DueDateType { Value = date };

            return this;
        }

        /// <summary>
        /// Agrega una nota o comentario adicional a la factura.
        /// </summary>
        /// <param name="text">Texto libre con información adicional para el comprador.</param>
        /// <returns>Instancia actual de <see cref="InvoiceBuilder"/> para encadenar métodos.</returns>
        public InvoiceBuilder WithNote(string text)
        {
            Invoice.Note = new NoteType[] { new NoteType { Value = text } };

            return this;
        }

        /// <summary>
        /// Define la moneda en la cual se emite la factura.
        /// </summary>
        /// <param name="currency">Objeto que contiene el código de la moneda (ejemplo: COP, USD).</param>
        /// <returns>Instancia actual de <see cref="InvoiceBuilder"/> para encadenar métodos.</returns>
        public InvoiceBuilder WithCurrency(TypeCurrency currency)
        {
            Invoice.DocumentCurrencyCode = new DocumentCurrencyCodeType { Value = currency.Code };

            return this;
        }

        /// <summary>
        /// Define el periodo de facturación (inicio y fin de prestación del servicio o entrega de bienes).
        /// </summary>
        /// <param name="startDate">Fecha de inicio del periodo.</param>
        /// <param name="endDate">Fecha de finalización del periodo.</param>
        /// <returns>Instancia actual de <see cref="InvoiceBuilder"/> para encadenar métodos.</returns>
        public InvoiceBuilder WithBillingPeriod(DateTime startDate, DateTime endDate)
        {
            Invoice.InvoicePeriod = new PeriodType[]
            {
                new PeriodType
                {
                    StartDate = new StartDateType { Value = startDate },
                    StartTime = new StartTimeType{ Value = startDate.ToString("HH:mm:ss") + "-05:00" },
                    EndDate = new EndDateType { Value = endDate },
                    EndTime = new EndTimeType { Value = endDate.ToString("HH:mm:ss") + "-05:00" }
                }
            };

            return this;
        }

        /// <summary>
        /// Asocia una orden de compra (<see cref="PurchaseOrder"/>) a la factura actual (<see cref="Invoice"/>).
        /// </summary>
        /// <param name="purchaseOrder">
        /// Objeto <see cref="PurchaseOrder"/> que contiene el número y la fecha de la orden de compra relacionada.
        /// </param>
        /// <returns>
        /// Retorna la misma instancia de <see cref="InvoiceBuilder"/> para permitir el encadenamiento de métodos (*fluent API*).
        /// </returns>
        /// <remarks>
        /// - La orden de compra se asigna en la propiedad <c>OrderReference</c> de la factura.  
        /// - Incluye el número (<c>ID</c>) y la fecha de emisión (<c>IssueDate</c>) de la orden.  
        /// - Útil para mantener la trazabilidad entre la factura electrónica y el pedido original.  
        /// </remarks>
        public InvoiceBuilder WithPurchaseOrder(PurchaseOrderDTO purchaseOrder)
        {
            Invoice.OrderReference = new OrderReferenceType
            {
                ID = new IDType { Value = purchaseOrder.Number },
                IssueDate = new IssueDateType { Value = purchaseOrder.Date }
            };

            return this;
        }

        /// <summary>
        /// Asocia una referencia de documento a la factura actual (<see cref="Invoice"/>).
        /// </summary>
        /// <param name="documentReference">
        /// Objeto <see cref="DocumentReference"/> que contiene la información del documento relacionado 
        /// (factura, nota crédito, nota débito u otros).
        /// </param>
        /// <returns>
        /// Retorna la misma instancia de <see cref="InvoiceBuilder"/> para permitir el encadenamiento de métodos (*fluent API*).
        /// </returns>
        /// <remarks>
        /// - Si el tipo de documento corresponde a <c>FACTURA_CONTINGENCIA_DIAN</c> o 
        ///   <c>FACTURA_CONTINGENCIA_FACTURADOR</c>, se asigna en <c>AdditionalDocumentReference</c>.  
        /// - Para otros documentos, se asigna en <c>BillingReference</c>, donde dependiendo de las banderas 
        ///   <c>IsInvoice</c>, <c>IsCreditNote</c> y <c>IsDebitNote</c>, se llena la referencia correspondiente:  
        ///   - <c>InvoiceDocumentReference</c> → Factura  
        ///   - <c>CreditNoteDocumentReference</c> → Nota crédito  
        ///   - <c>DebitNoteDocumentReference</c> → Nota débito  
        /// - Cada referencia incluye número, CUFE, algoritmo del CUFE, tipo de documento y fecha de emisión.
        /// </remarks>
        public InvoiceBuilder WithReference(DocumentReferenceDTO documentReference)
        {
            if (documentReference.TypeDocument.Code == TypeDocumentStatic.FACTURA_CONTINGENCIA_DIAN ||
                documentReference.TypeDocument.Code == TypeDocumentStatic.FACTURA_CONTINGENCIA_FACTURADOR)
            {
                Invoice.AdditionalDocumentReference = new DocumentReferenceType[]
                {
                    new DocumentReferenceType
                    {
                        ID = new IDType { Value = documentReference.Number },
                        UUID = new UUIDType
                        {
                            schemeName = documentReference.CufeAlgorithm,
                            Value = documentReference.Cufe
                        },
                        IssueDate = new IssueDateType { Value = documentReference.Date },
                        DocumentTypeCode = new DocumentTypeCodeType { Value = documentReference.TypeDocument.Code }
                    }
                };
            }
            else
            {
                Invoice.BillingReference = new BillingReferenceType[]
                {
                    new BillingReferenceType
                    {
                        InvoiceDocumentReference = !documentReference.IsInvoice ? null : new DocumentReferenceType
                        {
                            ID = new IDType { Value = documentReference.Number },
                            UUID = new UUIDType
                            {
                                schemeName = documentReference.CufeAlgorithm,
                                Value = documentReference.Cufe
                            },
                            DocumentTypeCode = new DocumentTypeCodeType { Value = documentReference.TypeDocument.Code },
                            IssueDate = new IssueDateType { Value = documentReference.Date }
                        },
                        CreditNoteDocumentReference = !documentReference.IsCreditNote ? null : new DocumentReferenceType
                        {
                            ID = new IDType { Value = documentReference.Number },
                            UUID = new UUIDType
                            {
                                schemeName = documentReference.CufeAlgorithm,
                                Value = documentReference.Cufe
                            },
                            DocumentTypeCode = new DocumentTypeCodeType { Value = documentReference.TypeDocument.Code },
                            IssueDate = new IssueDateType { Value = documentReference.Date }
                        },
                        DebitNoteDocumentReference = !documentReference.IsDebitNote ? null : new DocumentReferenceType
                        {
                            ID = new IDType { Value = documentReference.Number },
                            UUID = new UUIDType
                            {
                                schemeName = documentReference.CufeAlgorithm,
                                Value = documentReference.Cufe
                            },
                            DocumentTypeCode = new DocumentTypeCodeType { Value = documentReference.TypeDocument.Code },
                            IssueDate = new IssueDateType { Value = documentReference.Date }
                        }
                    }
                };
            }

            return this;
        }

        /// <summary>
        /// Agrega la información de extensión exigida por la DIAN (Colombia) a la factura electrónica.
        /// </summary>
        /// <param name="business">
        /// Objeto que contiene los datos del emisor y del software registrado en la DIAN, incluyendo:  
        /// - Resolución de numeración autorizada (rango, prefijo, vigencia).  
        /// - Identificación del país de emisión.  
        /// - Identificación del proveedor de software (NIT, SoftwareID).  
        /// - Código de seguridad del software (SoftwareSecurityCode).  
        /// - Identificación del proveedor de autorización (DIAN).  
        /// </param>
        /// <returns>Instancia actual de <see cref="InvoiceBuilder"/> para encadenar métodos.</returns>
        /// <remarks>
        /// Esta extensión se incluye en el nodo <c>UBLExtensions</c> del XML UBL, 
        /// en cumplimiento con la normatividad de la DIAN para facturación electrónica.
        /// </remarks>
        public InvoiceBuilder WithExtensionDian(Business business)
        {
            var dianExtensions = new DianExtensionsType
            {
                InvoiceControl = new InvoiceControl
                {
                    InvoiceAuthorization = new NumericType1 { Value = decimal.Parse(business.NumberRanges.FirstOrDefault().ResolutionNumber) },
                    AuthorizationPeriod = new PeriodType
                    {
                        StartDate = new StartDateType { Value = (DateTime)business.NumberRanges.FirstOrDefault().StartDate },
                        EndDate = new EndDateType { Value = (DateTime)business.NumberRanges.FirstOrDefault().EndDate }
                    },
                    AuthorizedInvoices = new AuthrorizedInvoices
                    {
                        Prefix = business.NumberRanges.FirstOrDefault().Prefix,
                        From = business.NumberRanges.FirstOrDefault().StartNumber,
                        To = business.NumberRanges.FirstOrDefault().EndNumber
                    }
                },
                InvoiceSource = new CountryType
                {
                    IdentificationCode = new IdentificationCodeType
                    {
                        listAgencyID = "6",
                        listAgencyName = "United Nations Economic Commission for Europe",
                        listSchemeURI = "urn:oasis:names:specification:ubl:codelist:gc:CountryIdentificationCode-2.1",
                        Value = business.IdCountryNavigation.Code
                    }
                },
                SoftwareProvider = new SoftwareProvider
                {
                    ProviderID = new coID2Type
                    {
                        schemeAgencyID = "195",
                        schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                        schemeName = "31",
                        schemeID = business.TaxId.CalcularDigitoVerificador().ToString(),
                        Value = business.TaxId // nit proveedor software
                    },
                    SoftwareID = new IdentifierType1
                    {
                        schemeAgencyID = "195",
                        schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                        Value = business.IdentificationSoftware // identificador software   
                    }
                },
                SoftwareSecurityCode = new IdentifierType1
                {
                    schemeAgencyID = "195",
                    schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                    Value = CryptographyHelper.Sha384(business.IdentificationSoftware + business.PinSoftware + Invoice.ID.Value)
                },
                AuthorizationProvider = new AuthorizationProviderType
                {
                    AuthorizationProviderID = new IdentifierType1
                    {
                        schemeAgencyID = "195",
                        schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                        schemeName = "31",
                        schemeID = "800197268".CalcularDigitoVerificador().ToString(), // 4
                        Value = "800197268" // nit dian
                    }
                },
                QRCode = new QRCodeType { Value = "{{QR_CODE_VALUE}}" }
            };

            Invoice.UBLExtensions[0] = new UBLExtensionType
            {
                ExtensionContent = new ExtensionContentType { Any = dianExtensions.SerializeXmlElement() }
            };

            return this;
        }


        /// <summary>
        /// Configura los datos del emisor (AccountingSupplierParty) de la factura electrónica 
        /// utilizando la información de la entidad <see cref="Business"/> y el tipo de impuesto (<see cref="TypeTax"/>).
        /// </summary>
        /// <param name="business">
        /// Objeto que contiene la información de la empresa emisora, incluyendo:
        /// - Nombre comercial
        /// - Dirección
        /// - Ciudad, departamento y país
        /// - Identificación tributaria (NIT y DV)
        /// - Responsabilidad fiscal y régimen tributario
        /// - Datos de contacto (teléfono y correo electrónico)
        /// </param>
        /// <param name="typeTax">
        /// Objeto que define el esquema tributario aplicable a la factura (código y nombre del impuesto).
        /// </param>
        /// <returns>
        /// Retorna la instancia actual de <see cref="InvoiceBuilder"/> para permitir un encadenamiento fluido de métodos.
        /// </returns>
        /// <remarks>
        /// Este método construye el nodo <c>AccountingSupplierParty</c> en el XML UBL de la factura,
        /// incluyendo:
        /// - Identificación del emisor (tipo de contribuyente, NIT, DV).
        /// - Dirección física y fiscal del emisor.
        /// - Esquema tributario (TaxScheme).
        /// - Datos legales y de registro mercantil.
        /// - Información de contacto.
        /// 
        /// Cumple con la normativa de la DIAN (Colombia) para facturación electrónica.
        /// </remarks>
        public InvoiceBuilder WithEmitter(Business business, TypeTax typeTax)
        {
            Invoice.AccountingSupplierParty = new SupplierPartyType
            {
                AdditionalAccountID = new AdditionalAccountIDType[]
                {
                    new AdditionalAccountIDType
                    {
                        schemeAgencyID = "195",
                        Value = business.IdTypeContributorNavigation.Code // tipo de contribuyente
                    }
                },
                Party = new PartyType
                {
                    PartyName = new PartyNameType[]
                    {
                        new PartyNameType
                        {
                            Name = new NameType1 { Value = business.BusinessName }
                        }
                    },
                    PhysicalLocation = new LocationType1
                    {
                        Address = new AddressType
                        {
                            ID = business.IdCityNavigation.Code != null ?
                                new IDType { Value = business.IdCityNavigation.Code } : null,
                            CityName = business.IdCityNavigation.Name != null ?
                                new CityNameType { Value = business.IdCityNavigation.Name } : null,
                            CountrySubentity = business.IdStateNavigation.Name != null ?
                                new CountrySubentityType { Value = business.IdStateNavigation.Name } : null,
                            CountrySubentityCode = business.IdStateNavigation.Code != null ?
                                new CountrySubentityCodeType { Value = business.IdStateNavigation.Code } : null,

                            AddressLine = new AddressLineType[]
                            {
                                new AddressLineType { Line =  new LineType{ Value = business.Address } }
                            },
                            Country = new CountryType
                            {
                                IdentificationCode = new IdentificationCodeType { Value = business.IdCountryNavigation.Code },
                                Name = new NameType1
                                {
                                    languageID = "es",
                                    Value = business.IdCountryNavigation.Name
                                }
                            }
                        }
                    },
                    PartyTaxScheme = new PartyTaxSchemeType[]
                    {
                        new PartyTaxSchemeType
                        {
                            RegistrationName = new RegistrationNameType { Value = business.BusinessName },
                            CompanyID = new CompanyIDType
                            {
                                schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                                schemeAgencyID = "195",
                                schemeName = "31", // nit
                                schemeID = business.TaxId.CalcularDigitoVerificador().ToString(), // dv
                                Value = business.TaxId
                            },
                            RegistrationAddress = new AddressType
                            {
                                ID = business.IdCityNavigation.Code != null ?
                                new IDType { Value = business.IdCityNavigation.Code } : null,
                                CityName = business.IdCityNavigation.Name != null ?
                                    new CityNameType { Value = business.IdCityNavigation.Name } : null,
                                CountrySubentity = business.IdStateNavigation.Name != null ?
                                    new CountrySubentityType { Value = business.IdStateNavigation.Name } : null,
                                CountrySubentityCode = business.IdStateNavigation.Code != null ?
                                    new CountrySubentityCodeType { Value = business.IdStateNavigation.Code } : null,

                                AddressLine = new AddressLineType[]
                                {
                                    new AddressLineType { Line =  new LineType{ Value = business.Address } }
                                },
                                Country = new CountryType
                                {
                                    IdentificationCode = new IdentificationCodeType { Value = business.IdCountryNavigation.Code },
                                    Name = new NameType1
                                    {
                                        languageID = "es",
                                        Value = business.IdCountryNavigation.Name
                                    }
                                }
                            },
                            TaxLevelCode = new TaxLevelCodeType
                            {
                                listName =business.IdTypeTaxRegimeNavigation.Code ,
                                Value = business.IdTypeFiscalResponsibilityNavigation.Code
                            },
                            TaxScheme = new TaxSchemeType
                            {
                                ID = new IDType { Value = typeTax.Code},
                                Name = new NameType1 { Value = typeTax.Name }
                            }
                        }
                    },
                    PartyLegalEntity = new PartyLegalEntityType[]
                    {
                        new PartyLegalEntityType
                        {
                            RegistrationName = new RegistrationNameType { Value = business.BusinessName },
                            CompanyID = new CompanyIDType
                            {
                                schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                                schemeAgencyID = "195",
                                schemeName = "31", // nit
                                schemeID = business.TaxId.CalcularDigitoVerificador().ToString(), // dv
                                Value = business.TaxId
                            },
                            CorporateRegistrationScheme = new CorporateRegistrationSchemeType
                            {
                                ID = new IDType { Value = business.NumberRanges.FirstOrDefault().Prefix },
                                Name = new NameType1 { Value = business.CommercialRegistration }
                            }
                        }
                    },
                    Contact = business.Phone == null && business.Email == null ? null : new ContactType
                    {
                        Telephone = new TelephoneType { Value = business.Phone },
                        ElectronicMail = new ElectronicMailType { Value = business.Email }
                    }
                }
            };

            return this;
        }

        /// <summary>
        /// Configura los datos del adquirente o cliente (AccountingCustomerParty) de la factura electrónica 
        /// utilizando la información de la entidad <see cref="Customer"/> y el tipo de impuesto (<see cref="TypeTax"/>).
        /// </summary>
        /// <param name="customer">
        /// Objeto que contiene la información del cliente o comprador, incluyendo:
        /// - Tipo de contribuyente y tipo de identificación (NIT, CC, CE, etc.)
        /// - Número de identificación y dígito de verificación (DV)
        /// - Nombre o razón social
        /// - Dirección (ciudad, departamento, país, dirección física)
        /// - Responsabilidad fiscal y régimen tributario
        /// - Información legal (registro mercantil, entidad jurídica)
        /// - Datos de contacto (teléfono y correo electrónico)
        /// </param>
        /// <param name="typeTax">
        /// Objeto que define el esquema tributario aplicable al cliente en la factura (código y nombre del impuesto).
        /// </param>
        /// <returns>
        /// Retorna la instancia actual de <see cref="InvoiceBuilder"/> para permitir un encadenamiento fluido de métodos.
        /// </returns>
        /// <remarks>
        /// Este método construye el nodo <c>AccountingCustomerParty</c> en el XML UBL de la factura,
        /// incluyendo:
        /// - Identificación tributaria del cliente.
        /// - Dirección física y ubicación geográfica.
        /// - Esquema tributario (TaxScheme).
        /// - Información legal de la empresa o persona natural.
        /// - Participación accionaria (en caso de persona jurídica, por defecto 100%).
        /// - Datos de contacto (teléfono y correo electrónico).
        /// 
        /// Cumple con la normativa de la DIAN (Colombia) para facturación electrónica.
        /// </remarks>
        public InvoiceBuilder WhitCustomer(Customer customer, TypeTax typeTax)
        {
            Invoice.AccountingCustomerParty = new CustomerPartyType[]
            {
                new CustomerPartyType
                {
                    AdditionalAccountID = new AdditionalAccountIDType[]
                    {
                        new AdditionalAccountIDType
                        {
                            schemeAgencyID = "195",
                            Value = customer.IdTypeContributorNavigation.Code
                        }
                    },
                    Party = new PartyType
                    {
                        PartyIdentification = customer.IdTypeContributorNavigation.Code == TypeContributorStatic.PERSOLA_JURIDICA ? null : new PartyIdentificationType[]
                        {
                            new PartyIdentificationType
                            {
                                ID = new IDType
                                {
                                    schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                                    schemeAgencyID = "195",
                                    schemeName = customer.IdTypeIdentificationNavigation.Code,
                                    schemeID = customer.Dni.CalcularDigitoVerificador().ToString(),
                                    Value = customer.Dni
                                }
                            }
                        },
                        PartyName = new PartyNameType[]
                        {
                            new PartyNameType
                            {
                                Name = new NameType1 { Value = customer.Name }
                            }
                        },
                        PhysicalLocation = new LocationType1
                        {
                            Address = new AddressType
                            {
                                ID = customer.IdCityNavigation.Code != null ?
                                        new IDType { Value = customer.IdCityNavigation.Code } : null,
                                CityName = customer.IdCityNavigation.Name != null ?
                                    new CityNameType { Value = customer.IdCityNavigation.Name } : null,
                                CountrySubentity = customer.IdStateNavigation.Name != null ?
                                    new CountrySubentityType { Value = customer.IdStateNavigation.Name } : null,
                                CountrySubentityCode = customer.IdStateNavigation.Code != null ?
                                    new CountrySubentityCodeType { Value = customer.IdStateNavigation.Code } : null,

                                AddressLine = new AddressLineType[]
                                {
                                    new AddressLineType { Line =  new LineType{ Value = customer.Address } }
                                },
                                Country = new CountryType
                                {
                                    IdentificationCode = new IdentificationCodeType { Value = customer.IdCountryNavigation.Code },
                                    Name = new NameType1
                                    {
                                        languageID = "es",
                                        Value = customer.IdCountryNavigation.Name
                                    }
                                }
                            }
                        },
                        PartyTaxScheme = new PartyTaxSchemeType[]
                        {
                            new PartyTaxSchemeType
                            {
                                RegistrationName = new RegistrationNameType { Value = customer.Name },
                                CompanyID = new CompanyIDType
                                {
                                    schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                                    schemeAgencyID = "195",
                                    schemeName = customer.IdTypeIdentificationNavigation.Code,
                                    schemeID = customer.Dni.CalcularDigitoVerificador().ToString(), // dv
                                    Value = customer.Dni
                                },
                                TaxLevelCode = new TaxLevelCodeType
                                {
                                    listName = customer.IdTypeTaxRegimeNavigation.Code,
                                    Value = customer.IdTypeFiscalResponsibilityNavigation.Code
                                },
                                TaxScheme = new TaxSchemeType
                                {
                                    ID = new IDType { Value = typeTax.Code },
                                    Name = new NameType1 { Value = typeTax.Name }
                                }
                            }
                        },
                        PartyLegalEntity = new PartyLegalEntityType[]
                        {
                            new PartyLegalEntityType
                            {
                                RegistrationName = new RegistrationNameType { Value = customer.Name },
                                CompanyID = new CompanyIDType
                                {
                                    schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                                    schemeAgencyID = "195",
                                    schemeName = customer.IdTypeIdentificationNavigation.Code,
                                    schemeID = customer.Dni.CalcularDigitoVerificador().ToString(), // dv
                                    Value = customer.Dni
                                },
                                CorporateRegistrationScheme = new CorporateRegistrationSchemeType
                                {
                                    Name = new NameType1 { Value = customer.CommercialRegistration }
                                },
                                ShareholderParty = new ShareholderPartyType[]
                                {
                                    new ShareholderPartyType
                                    {
                                        PartecipationPercent = new PartecipationPercentType { Value = 100 }
                                    }
                                }
                            }
                        },
                        Contact = customer.Phone == null && customer.Email == null ? null : new ContactType
                        {
                            Telephone = new TelephoneType { Value = customer.Phone },
                            ElectronicMail = new ElectronicMailType { Value = customer.Email }
                        }
                    }
                }
            };


            return this;
        }

        /// <summary>
        /// Agrega un cliente al comprobante (Invoice) o actualiza su porcentaje de participación si ya existe.
        /// </summary>
        /// <param name="customer">
        /// Objeto <see cref="Customer"/> que contiene la información del cliente a asociar a la factura.
        /// </param>
        /// <param name="percentageParticipation">
        /// Porcentaje de participación del cliente dentro de la factura.
        /// </param>
        /// <param name="typeTax">
        /// Tipo de impuesto (<see cref="TypeTax"/>) que aplica al cliente dentro del documento.
        /// </param>
        /// <returns>
        /// Retorna la misma instancia de <see cref="InvoiceBuilder"/> para permitir el encadenamiento de métodos (*fluent API*).
        /// </returns>
        /// <remarks>
        /// - Si el cliente ya existe en la lista de <c>AccountingCustomerParty</c>, se actualiza únicamente el campo 
        ///   <c>ParticipationPercent</c>.  
        /// - Si no existe, se crea un nuevo <see cref="CustomerPartyType"/> con toda la información tributaria, legal y de contacto,
        ///   y se añade a la colección.  
        /// - La información se asigna siguiendo las normas de identificación de la DIAN (Colombia), incluyendo NIT, tipo de 
        ///   identificación, régimen fiscal, responsabilidad fiscal, ubicación geográfica y datos de contacto.  
        /// </remarks>
        public InvoiceBuilder AddCustomer(Customer customer, decimal percentageParticipation, TypeTax typeTax)
        {
            var accountingCustomerList = Invoice.AccountingCustomerParty?.ToList() ?? new List<CustomerPartyType>();

            bool agregarAccountingCustomer = true;
            for (int x = 0; x < accountingCustomerList.Count; x++)
            {
                if (accountingCustomerList[x].Party.PartyTaxScheme[0].CompanyID.Value == customer.Dni)
                {
                    accountingCustomerList[x].Party.PartyLegalEntity[0].ShareholderParty[0].PartecipationPercent.Value = percentageParticipation;
                    agregarAccountingCustomer = false;
                }
            }

            if (agregarAccountingCustomer)
            {
                var customerParty = new CustomerPartyType
                {
                    AdditionalAccountID = new AdditionalAccountIDType[]
                    {
                        new AdditionalAccountIDType
                        {
                            schemeAgencyID = "195",
                            Value = customer.IdTypeContributorNavigation.Code
                        }
                    },
                    Party = new PartyType
                    {
                        PartyIdentification = customer.IdTypeContributorNavigation.Code == TypeContributorStatic.PERSOLA_JURIDICA ? null : new PartyIdentificationType[]
                        {
                            new PartyIdentificationType
                            {
                                ID = new IDType
                                {
                                    schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                                    schemeAgencyID = "195",
                                    schemeName = customer.IdTypeIdentificationNavigation.Code,
                                    schemeID = customer.Dni.CalcularDigitoVerificador().ToString(),
                                    Value =customer.Dni
                                }
                            }
                        },
                        PartyName = new PartyNameType[]
                        {
                            new PartyNameType
                            {
                                Name = new NameType1 { Value = customer.Name }
                            }
                        },
                        PhysicalLocation = new LocationType1
                        {
                            Address = new AddressType
                            {
                                ID = customer.IdCityNavigation.Code != null ?
                                        new IDType { Value = customer.IdCityNavigation.Code } : null,
                                CityName = customer.IdCityNavigation.Name != null ?
                                    new CityNameType { Value = customer.IdCityNavigation.Name } : null,
                                CountrySubentity = customer.IdStateNavigation.Name != null ?
                                    new CountrySubentityType { Value = customer.IdStateNavigation.Name } : null,
                                CountrySubentityCode = customer.IdStateNavigation.Code != null ?
                                    new CountrySubentityCodeType { Value = customer.IdStateNavigation.Code } : null,


                                AddressLine = new AddressLineType[]
                                {
                                    new AddressLineType { Line =  new LineType{ Value = customer.Address } }
                                },
                                Country = new CountryType
                                {
                                    IdentificationCode = new IdentificationCodeType { Value = customer.IdCountryNavigation.Code },
                                    Name = new NameType1
                                    {
                                        languageID = "es",
                                        Value = customer.IdCountryNavigation.Name
                                    }
                                }
                            }
                        },
                        PartyTaxScheme = new PartyTaxSchemeType[]
                        {
                            new PartyTaxSchemeType
                            {
                                RegistrationName = new RegistrationNameType { Value = customer.Name },
                                CompanyID = new CompanyIDType
                                {
                                    schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                                    schemeAgencyID = "195",
                                    schemeName = customer.IdTypeIdentificationNavigation.Code,
                                    schemeID = customer.Dni.CalcularDigitoVerificador().ToString(),
                                    Value = customer.Dni
                                },
                                TaxLevelCode = new TaxLevelCodeType
                                {
                                    listName = customer.IdTypeTaxRegimeNavigation.Code,
                                    Value = customer.IdTypeFiscalResponsibilityNavigation.Code
                                },
                                TaxScheme = new TaxSchemeType
                                {
                                    ID = new IDType { Value = typeTax.Code },
                                    Name = new NameType1 { Value = typeTax.Name }
                                }
                            }
                        },
                        PartyLegalEntity = new PartyLegalEntityType[]
                        {
                            new PartyLegalEntityType
                            {
                                RegistrationName = new RegistrationNameType { Value = customer.Name },
                                CompanyID = new CompanyIDType
                                {
                                    schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                                    schemeAgencyID = "195",
                                    schemeName = customer.IdTypeIdentificationNavigation.Code,
                                    schemeID = customer.Dni.CalcularDigitoVerificador().ToString(),
                                    Value = customer.Dni
                                },
                                CorporateRegistrationScheme = new CorporateRegistrationSchemeType
                                {
                                    Name = new NameType1 { Value = customer.CommercialRegistration }
                                },
                                ShareholderParty = new ShareholderPartyType[]
                                {
                                    new ShareholderPartyType
                                    {
                                        PartecipationPercent = new PartecipationPercentType { Value = percentageParticipation }
                                    }
                                }
                            }
                        },
                        Contact = customer.Phone == null && customer.Email == null ? null : new ContactType
                        {
                            Telephone = new TelephoneType { Value = customer.Phone },
                            ElectronicMail = new ElectronicMailType { Value = customer.Email }
                        }
                    }
                };

                accountingCustomerList.Add(customerParty);
            }

            Invoice.AccountingCustomerParty = accountingCustomerList.ToArray();

            return this;
        }

        /// <summary>
        /// Agrega la información de entrega (<see cref="DeliveryDetails"/>) a la factura actual (<see cref="Invoice"/>).
        /// </summary>
        /// <param name="deliveryDetails">
        /// Objeto <see cref="DeliveryDetails"/> que contiene la fecha, hora, dirección y datos del transportador
        /// (cuando aplique).
        /// </param>
        /// <param name="typeTax">
        /// Tipo de impuesto (<see cref="TypeTax"/>) aplicable al transportador en la entrega.
        /// </param>
        /// <returns>
        /// Retorna la misma instancia de <see cref="InvoiceBuilder"/> para permitir el encadenamiento de métodos (*fluent API*).
        /// </returns>
        /// <remarks>
        /// Este método llena la sección <c>Delivery</c> de la factura con la siguiente información:
        /// 
        /// - **Fecha y hora de entrega**: Se asigna en <c>ActualDeliveryDate</c> y <c>ActualDeliveryTime</c>
        ///   (incluye zona horaria -05:00).  
        /// - **Dirección de entrega**: Incluye ciudad, estado/departamento, país y dirección detallada.  
        /// - **Transportador (DeliveryParty)**:  
        ///   - Solo se asigna si existe información en <c>deliveryDetails.Conveyor</c>.  
        ///   - Contiene identificación, nombre, ubicación, esquema tributario y datos de contacto.  
        ///   - Cumple con las especificaciones de la DIAN para facturación electrónica en Colombia, incluyendo:  
        ///     - Identificación (NIT o cédula) con cálculo del dígito de verificación.  
        ///     - Nombre legal y razón social.  
        ///     - Régimen fiscal y responsabilidad fiscal.  
        ///     - Dirección física y país.  
        ///     - Datos de contacto (teléfono y correo electrónico).  
        /// - Se incluye el esquema tributario del transportador usando el parámetro <paramref name="typeTax"/>.
        /// </remarks>
        public InvoiceBuilder WithDeliveryDetails(DeliveryDetailsDTO deliveryDetails, TypeTax typeTax)
        {
            Invoice.Delivery = new DeliveryType[]
            {
                new DeliveryType
                {
                    ActualDeliveryDate = new ActualDeliveryDateType { Value = deliveryDetails.Date},
                    ActualDeliveryTime = new ActualDeliveryTimeType { Value =  deliveryDetails.Date.ToString("HH:mm:ss") + "-05:00"},
                    DeliveryAddress = new AddressType
                    {
                        ID =  deliveryDetails.Address.City.Code  != null ?
                            new IDType { Value = deliveryDetails.Address.City.Code } : null,
                        CityName = deliveryDetails.Address.City.Name != null ?
                            new CityNameType { Value = deliveryDetails.Address.City.Name } : null,
                        CountrySubentity = deliveryDetails.Address.State.Name != null ?
                            new CountrySubentityType { Value = deliveryDetails.Address.State.Name } : null,
                        CountrySubentityCode =  deliveryDetails.Address.State.Code != null ?
                            new CountrySubentityCodeType { Value = deliveryDetails.Address.State.Code } : null,

                        AddressLine = new AddressLineType[]
                        {
                            new AddressLineType { Line =  new LineType{ Value = deliveryDetails.Address.Line } }
                        },
                        Country = new CountryType
                        {
                            IdentificationCode = new IdentificationCodeType { Value = deliveryDetails.Address.Country.Code },
                            Name = new NameType1
                            {
                                languageID = "es",
                                Value = deliveryDetails.Address.Country.Name
                            }
                        }
                    },
                    DeliveryParty = deliveryDetails.Conveyor == null ? null : new PartyType
                    {
                        PartyIdentification =  deliveryDetails.Conveyor.IdTypeContributorNavigation.Code == TypeContributorStatic.PERSOLA_JURIDICA ? null : new PartyIdentificationType[]
                        {
                            new PartyIdentificationType
                            {
                                ID = new IDType
                                {
                                    schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                                    schemeAgencyID = "195",
                                    schemeName = deliveryDetails.Conveyor.IdTypeIdentificationNavigation.Code,
                                    schemeID = deliveryDetails.Conveyor.Dni.CalcularDigitoVerificador().ToString(), // dv
                                    Value = deliveryDetails.Conveyor.Dni
                                }
                            }
                        },
                        PartyName = new PartyNameType[]
                        {
                            new PartyNameType
                            {
                                Name = new NameType1 { Value = deliveryDetails.Conveyor.Name }
                            }
                        },
                        PhysicalLocation = new LocationType1
                        {
                            Address = new AddressType
                            {
                                ID = deliveryDetails.Conveyor.IdCityNavigation.Code != null ?
                                    new IDType { Value = deliveryDetails.Conveyor.IdCityNavigation.Code } : null,
                                CityName = deliveryDetails.Conveyor.IdCityNavigation.Name != null ?
                                    new CityNameType { Value = deliveryDetails.Conveyor.IdCityNavigation.Name } : null,
                                CountrySubentity = deliveryDetails.Conveyor.IdStateNavigation.Name != null ?
                                    new CountrySubentityType { Value = deliveryDetails.Conveyor.IdStateNavigation.Name } : null,
                                CountrySubentityCode = deliveryDetails.Conveyor.IdStateNavigation.Code != null ?
                                    new CountrySubentityCodeType { Value = deliveryDetails.Conveyor.IdStateNavigation.Code } : null,

                                AddressLine = new AddressLineType[]
                                {
                                    new AddressLineType { Line =  new LineType{ Value =deliveryDetails.Conveyor.Address } }
                                },
                                Country = new CountryType
                                {
                                    IdentificationCode = new IdentificationCodeType { Value =deliveryDetails.Conveyor.IdCountryNavigation.Code },
                                    Name = new NameType1
                                    {
                                        languageID = "es",
                                        Value = deliveryDetails.Conveyor.IdCountryNavigation.Name
                                    }
                                }
                            }
                        },
                        PartyTaxScheme = new PartyTaxSchemeType[]
                        {
                            new PartyTaxSchemeType
                            {
                                RegistrationName = new RegistrationNameType { Value = deliveryDetails.Conveyor.Name },
                                CompanyID = new CompanyIDType
                                {
                                    schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                                    schemeAgencyID = "195",
                                    schemeName =  deliveryDetails.Conveyor.IdTypeIdentificationNavigation.Code,
                                    schemeID = deliveryDetails.Conveyor.Dni.CalcularDigitoVerificador().ToString(), // dv
                                    Value = deliveryDetails.Conveyor.Dni
                                },
                                TaxLevelCode = new TaxLevelCodeType
                                {
                                    listName = "05",
                                    Value = deliveryDetails.Conveyor.IdTypeFiscalResponsibilityNavigation.Code
                                },
                                TaxScheme = new TaxSchemeType
                                {
                                    ID = new IDType { Value = typeTax.Code },
                                    Name = new NameType1 { Value = typeTax.Name }
                                }
                            }
                        },
                        PartyLegalEntity = new PartyLegalEntityType[]
                        {
                            new PartyLegalEntityType
                            {
                                RegistrationName = new RegistrationNameType { Value = deliveryDetails.Conveyor.Name },
                                CompanyID = new CompanyIDType
                                {
                                    schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                                    schemeAgencyID = "195",
                                    schemeName =  deliveryDetails.Conveyor.IdTypeIdentificationNavigation.Code,
                                    schemeID = deliveryDetails.Conveyor.Dni.CalcularDigitoVerificador().ToString(), // dv
                                    Value = deliveryDetails.Conveyor.Dni
                                },
                                CorporateRegistrationScheme = new CorporateRegistrationSchemeType
                                {
                                    Name = new NameType1 { Value = deliveryDetails.Conveyor.CommercialRegistration }
                                }
                            }
                        },
                        Contact = deliveryDetails.Conveyor.Phone == null && deliveryDetails.Conveyor.Email == null ? null : new ContactType
                        {
                            Telephone = new TelephoneType { Value =deliveryDetails.Conveyor.Phone },
                            ElectronicMail = new ElectronicMailType { Value = deliveryDetails.Conveyor.Email }
                        }
                    }
                }
            };

            return this;
        }

        /// <summary>
        /// Registra un anticipo (<see cref="AdvanceDTO"/>) en la factura actual (<see cref="Invoice"/>).
        /// </summary>
        /// <param name="advance">
        /// Objeto <see cref="AdvanceDTO"/> que contiene la información del anticipo, incluyendo identificador,
        /// valor, fechas y observaciones.
        /// </param>
        /// <returns>
        /// Retorna la misma instancia de <see cref="InvoiceBuilder"/> para permitir el encadenamiento de métodos (*fluent API*).
        /// </returns>
        /// <remarks>
        /// Este método llena la sección <c>PrepaidPayment</c> de la factura con la siguiente información:
        /// - <c>ID</c>: Identificador único del anticipo.  
        /// - <c>PaidAmount</c>: Valor del anticipo, expresado en la misma moneda de la factura (<c>DocumentCurrencyCode</c>).  
        /// - <c>PaidDate</c> y <c>PaidTime</c>: Fecha y hora en la que se efectuó el pago.  
        /// - <c>ReceivedDate</c>: Fecha en la que se recibió el pago.  
        /// - <c>InstructionID</c>: Instrucciones u observaciones adicionales asociadas al anticipo.  
        /// 
        /// Esta información es obligatoria en escenarios donde exista un pago anticipado parcial o total
        /// que debe reflejarse en la factura electrónica para efectos tributarios y contables.
        /// </remarks>
        public InvoiceBuilder WithAdvance(AdvanceDTO advance)
        {
            Invoice.PrepaidPayment = new PaymentType[]
            {
                new PaymentType
                {
                    ID = new IDType { Value = advance.Identifier },
                    PaidAmount = new PaidAmountType
                    {
                        currencyID = Invoice.DocumentCurrencyCode.Value,
                        Value = advance.Value
                    },
                    PaidDate = new PaidDateType { Value = advance.PaymentDate },
                    PaidTime = new PaidTimeType { Value = advance.PaymentDate.ToString("HH:mm:ss") + "-05:00" },
                    ReceivedDate = new ReceivedDateType { Value = advance.DatePaymentReceived },
                    InstructionID = new InstructionIDType { Value = advance.Instructions }
                }
            };

            return this;
        }

        /// <summary>
        /// Configura los detalles de pago de la factura en construcción.
        /// </summary>
        /// <param name="paymentDetails">
        /// Objeto que contiene la información del pago, incluyendo:
        /// <list type="bullet">
        ///   <item><description><c>Form.Code</c>: Identificador del tipo de instrumento de pago.</description></item>
        ///   <item><description><c>Method.Code</c>: Código del método de pago (ejemplo: transferencia, tarjeta, efectivo).</description></item>
        ///   <item><description><c>Date</c>: Fecha de vencimiento del pago.</description></item>
        ///   <item><description><c>Identifier</c>: Identificador único del pago.</description></item>
        /// </list>
        /// </param>
        /// <returns>
        /// Devuelve la instancia actual de <see cref="InvoiceBuilder"/> 
        /// para permitir el encadenamiento de métodos (fluidez).
        /// </returns>
        public InvoiceBuilder WithPaymentDetails(DocumentPayment paymentInvoice)
        {
            Invoice.PaymentMeans = new PaymentMeansType[]
            {
                new PaymentMeansType
                {
                    ID = new IDType { Value = paymentInvoice.IdTypeFormPaymentNavigation.Code},
                    PaymentMeansCode = new PaymentMeansCodeType { Value = paymentInvoice.IdTypePaymentMethodsNavigation.Code },
                    PaymentDueDate = new PaymentDueDateType { Value = (DateTime)paymentInvoice.CreateDate },
                    PaymentID = new PaymentIDType[]
                    {
                        new PaymentIDType { Value = paymentInvoice.Identifier }
                    }
                }
            };

            return this;
        }

        /// <summary>
        /// Agrega un nuevo detalle de pago a la factura en construcción.
        /// </summary>
        /// <param name="paymentDetails">
        /// Objeto que contiene la información del pago a agregar, incluyendo:
        /// <list type="bullet">
        ///   <item><description><c>Form.Code</c>: Identificador del tipo de instrumento de pago.</description></item>
        ///   <item><description><c>Method.Code</c>: Código del método de pago (ejemplo: transferencia, tarjeta, efectivo).</description></item>
        ///   <item><description><c>Date</c>: Fecha de vencimiento del pago.</description></item>
        ///   <item><description><c>Identifier</c>: Identificador único del pago.</description></item>
        /// </list>
        /// </param>
        /// <returns>
        /// Devuelve la instancia actual de <see cref="InvoiceBuilder"/> 
        /// para permitir el encadenamiento de métodos (fluidez).
        /// </returns>
        public InvoiceBuilder AddPaymentDetail(DocumentPayment paymentInvoice)
        {
            var paymenMeans = Invoice.PaymentMeans != null ? Invoice.PaymentMeans.ToList() : new List<PaymentMeansType>();

            var payment = new PaymentMeansType
            {
                ID = new IDType { Value = paymentInvoice.IdTypeFormPaymentNavigation.Code },
                PaymentMeansCode = new PaymentMeansCodeType { Value = paymentInvoice.IdTypePaymentMethodsNavigation.Code },
                PaymentDueDate = new PaymentDueDateType { Value = (DateTime)paymentInvoice.CreateDate },
                PaymentID = new PaymentIDType[]
                {
                    new PaymentIDType { Value =  paymentInvoice.Identifier }
                }
            };

            paymenMeans.Add(payment);

            Invoice.PaymentMeans = paymenMeans.ToArray();

            return this;
        }


        /// <summary>
        /// Configura las condiciones de entrega de la factura en construcción.
        /// </summary>
        /// <param name="termsDelivery">
        /// Objeto que contiene la información de los términos de entrega, incluyendo:
        /// <list type="bullet">
        ///   <item><description><c>SpecialTerms</c>: Condiciones especiales relacionadas con la entrega.</description></item>
        ///   <item><description><c>deliveryCondition.Code</c>: Código que identifica la responsabilidad sobre el riesgo en la entrega.</description></item>
        ///   <item><description><c>deliveryCondition.Name</c>: Descripción de la condición de entrega o responsabilidad del riesgo.</description></item>
        /// </list>
        /// </param>
        /// <returns>
        /// Devuelve la instancia actual de <see cref="InvoiceBuilder"/> 
        /// para permitir el encadenamiento de métodos (fluidez).
        /// </returns>
        public InvoiceBuilder WithDeliveryTerms(TermsDeliveryDTO termsDelivery)
        {
            Invoice.DeliveryTerms = new DeliveryTermsType
            {
                SpecialTerms = new SpecialTermsType[]
                {
                    new SpecialTermsType { Value = termsDelivery.SpecialTerms }
                },
                LossRiskResponsibilityCode = new LossRiskResponsibilityCodeType { Value = termsDelivery.deliveryCondition.Code },
                LossRisk = new LossRiskType[]
                {
                    new LossRiskType { Value = termsDelivery.deliveryCondition.Name }
                }
            };

            return this;
        }


        /// <summary>
        /// Agrega un cargo adicional a la factura en construcción.
        /// </summary>
        /// <param name="chargeInvoice">
        /// Objeto que contiene la información del cargo a aplicar, incluyendo:
        /// <list type="bullet">
        ///   <item><description><c>IdTypeDetailedChargeNavigation.Name</c>: Razón o concepto del cargo.</description></item>
        ///   <item><description><c>Percentage</c>: Porcentaje del cargo (si aplica).</description></item>
        ///   <item><description><c>ChargeBase</c>: Base sobre la cual se calcula el cargo.</description></item>
        ///   <item><description><c>Amount</c>: Monto total del cargo.</description></item>
        /// </list>
        /// </param>
        /// <returns>
        /// Devuelve la instancia actual de <see cref="InvoiceBuilder"/> 
        /// para permitir el encadenamiento de métodos (fluidez).
        /// </returns>
        public InvoiceBuilder AddCharge(DocumentCharge chargeInvoice)
        {
            var list = Invoice.AllowanceCharge != null ? Invoice.AllowanceCharge.ToList() : new List<AllowanceChargeType>();

            var charge = new AllowanceChargeType
            {
                ID = new IDType { Value = (list.Count + 1).ToString() },
                ChargeIndicator = new ChargeIndicatorType { Value = true },
                AllowanceChargeReason = new AllowanceChargeReasonType[]
                {
                    new AllowanceChargeReasonType { Value = chargeInvoice.IdTypeDetailedChargeNavigation.Name }
                },
                MultiplierFactorNumeric = chargeInvoice.Percentage <= 0M && chargeInvoice.ChargeBase <= 0M ? null : new MultiplierFactorNumericType { Value = chargeInvoice.Percentage },
                Amount = new AmountType2
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = chargeInvoice.Amount
                },
                BaseAmount = chargeInvoice.ChargeBase <= 0M ? null : new BaseAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = chargeInvoice.ChargeBase
                }
            };

            list.Add(charge);

            Invoice.AllowanceCharge = list.ToArray();

            return this;
        }


        /// <summary>
        /// Agrega un descuento a la factura en construcción.
        /// </summary>
        /// <param name="invoiceDiscount">
        /// Objeto que contiene la información del descuento a aplicar, incluyendo:
        /// <list type="bullet">
        ///   <item><description><c>IdTypeDiscountNavigation.Code</c>: Código que identifica el tipo de descuento.</description></item>
        ///   <item><description><c>IdTypeDiscountNavigation.Name</c>: Descripción o razón del descuento.</description></item>
        ///   <item><description><c>Percentage</c>: Porcentaje del descuento (si aplica).</description></item>
        ///   <item><description><c>DiscountBase</c>: Base sobre la cual se calcula el descuento.</description></item>
        ///   <item><description><c>Amount</c>: Monto total del descuento.</description></item>
        /// </list>
        /// </param>
        /// <returns>
        /// Devuelve la instancia actual de <see cref="InvoiceBuilder"/> 
        /// para permitir el encadenamiento de métodos (fluidez).
        /// </returns>
        public InvoiceBuilder AddDiscount(DocumentDiscount invoiceDiscount)
        {
            var list = Invoice.AllowanceCharge != null ? Invoice.AllowanceCharge.ToList() : new List<AllowanceChargeType>();

            var allowance = new AllowanceChargeType
            {
                ID = new IDType { Value = (list.Count + 1).ToString() },
                ChargeIndicator = new ChargeIndicatorType { Value = false },
                AllowanceChargeReasonCode = new AllowanceChargeReasonCodeType { Value = invoiceDiscount.IdTypeDiscountNavigation.Code },
                AllowanceChargeReason = new AllowanceChargeReasonType[]
                {
                    new AllowanceChargeReasonType { Value = invoiceDiscount.Reason == "" ||  invoiceDiscount.Reason is null ? invoiceDiscount.IdTypeDiscountNavigation.Name : invoiceDiscount.Reason}
                },
                MultiplierFactorNumeric = invoiceDiscount.Percentage <= 0M && invoiceDiscount.DiscountBase <= 0M ? null : new MultiplierFactorNumericType { Value = invoiceDiscount.Percentage },
                Amount = new AmountType2
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = invoiceDiscount.Amount
                },
                BaseAmount = invoiceDiscount.DiscountBase <= 0M ? null : new BaseAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = invoiceDiscount.DiscountBase
                }
            };

            list.Add(allowance);

            Invoice.AllowanceCharge = list.ToArray();

            return this;
        }


        /// <summary>
        /// Configura el tipo de cambio aplicado en la factura en construcción.
        /// </summary>
        /// <param name="exchangeRate">
        /// Objeto que contiene la información del tipo de cambio, incluyendo:
        /// <list type="bullet">
        ///   <item><description><c>Origin.Code</c>: Código de la moneda de origen.</description></item>
        ///   <item><description><c>Destination.Code</c>: Código de la moneda de destino.</description></item>
        ///   <item><description><c>Change</c>: Valor de la tasa de cambio utilizada.</description></item>
        ///   <item><description><c>Date</c>: Fecha en la que se aplica el tipo de cambio.</description></item>
        /// </list>
        /// </param>
        /// <returns>
        /// Devuelve la instancia actual de <see cref="InvoiceBuilder"/> 
        /// para permitir el encadenamiento de métodos (fluidez).
        /// </returns>
        public InvoiceBuilder WithExchangeRate(ExchangeRateDTO exchangeRate)
        {
            Invoice.PaymentExchangeRate = new ExchangeRateType
            {
                SourceCurrencyCode = new SourceCurrencyCodeType { Value = exchangeRate.Origin.Code },
                SourceCurrencyBaseRate = new SourceCurrencyBaseRateType { Value = 1.00M },
                TargetCurrencyCode = new TargetCurrencyCodeType { Value = exchangeRate.Destination.Code },
                TargetCurrencyBaseRate = new TargetCurrencyBaseRateType { Value = 1.00M },
                CalculationRate = new CalculationRateType { Value = exchangeRate.Change },
                Date = new DateType1 { Value = exchangeRate.Date }
            };

            return this;
        }

        /// <summary>
        /// Agrega un resumen de impuestos normales a la factura en construcción.
        /// </summary>
        /// <param name="summary">
        /// Objeto que contiene la información del impuesto, incluyendo:
        /// <list type="bullet">
        ///   <item><description><c>Amount</c>: Valor total del impuesto.</description></item>
        ///   <item><description><c>Type.Code</c>: Código que identifica el tipo de impuesto (ejemplo: IVA, ICA).</description></item>
        ///   <item><description><c>Type.Name</c>: Nombre o descripción del tipo de impuesto.</description></item>
        ///   <item><description><c>Details</c>: Lista de detalles del impuesto, cada uno con:
        ///     <list type="bullet">
        ///       <item><description><c>TaxBase</c>: Base gravable del impuesto.</description></item>
        ///       <item><description><c>Amount</c>: Valor del impuesto calculado.</description></item>
        ///       <item><description><c>Percentage</c>: Porcentaje aplicado del impuesto.</description></item>
        ///       <item><description><c>PerUnit</c>: Valor del impuesto por unidad (cuando aplica).</description></item>
        ///     </list>
        ///   </description></item>
        /// </list>
        /// </param>
        /// <remarks>
        /// - Si no existen detalles de impuestos, se genera un subtotal con valores en cero para cumplir la estructura del documento.  
        /// - El método construye instancias de <see cref="TaxTotalType"/> y <see cref="TaxSubtotalType"/> con base en los datos suministrados.  
        /// - Los valores de <c>TaxableAmount</c>, <c>BaseUnitMeasure</c>, <c>PerUnitAmount</c> y <c>Percent</c> se asignan de manera condicional, según las reglas del modelo de impuestos.  
        /// </remarks>
        protected void AddSummaryNormalTax(DocumentTax summary)
        {
            var list = Invoice.TaxTotal != null ? Invoice.TaxTotal.ToList() : new List<TaxTotalType>();

            var taxTotal = new TaxTotalType
            {
                TaxAmount = new TaxAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = summary.Amount
                }
            };

            var details = new List<TaxSubtotalType>();


            var taxSubtotal = new TaxSubtotalType
            {
                TaxableAmount = summary.TaxBase <= 0M && summary.Amount > 0M ? null : new TaxableAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = summary.TaxBase
                },
                TaxAmount = new TaxAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = summary.Amount
                },
                BaseUnitMeasure = summary.Amount <= 0M || summary.Percentage > 0M || summary.TaxBase > 0M ? null : new BaseUnitMeasureType
                {
                    unitCode = "NIU",
                    Value = 1M
                },
                PerUnitAmount = summary.Amount <= 0M || summary.Percentage > 0M || summary.TaxBase > 0M ? null : new PerUnitAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = summary.PerUnit
                },
                TaxCategory = new TaxCategoryType
                {
                    Percent = summary.Percentage <= 0M && summary.TaxBase <= 0M && summary.Amount > 0M ? null : new PercentType1 { Value = summary.Percentage },
                    TaxScheme = new TaxSchemeType
                    {
                        ID = new IDType { Value = summary.IdTypeTaxNavigation.Code },
                        Name = new NameType1 { Value = summary.IdTypeTaxNavigation.Name }
                    }
                }
            };

            details.Add(taxSubtotal);

            taxTotal.TaxSubtotal = details.ToArray();

            list.Add(taxTotal);

            Invoice.TaxTotal = list.ToArray();
        }



        /// <summary>
        /// Agrega un resumen de impuestos retenidos a la factura en construcción.
        /// </summary>
        /// <param name="summary">
        /// Objeto que contiene la información de la retención, incluyendo:
        /// <list type="bullet">
        ///   <item><description><c>Amount</c>: Valor total de la retención aplicada.</description></item>
        ///   <item><description><c>Type.Code</c>: Código que identifica el tipo de retención (ejemplo: Retención en la fuente, ICA).</description></item>
        ///   <item><description><c>Type.Name</c>: Nombre o descripción del tipo de retención.</description></item>
        ///   <item><description><c>Details</c>: Lista de detalles de la retención, cada uno con:
        ///     <list type="bullet">
        ///       <item><description><c>TaxBase</c>: Base gravable sobre la cual se aplica la retención.</description></item>
        ///       <item><description><c>Amount</c>: Valor de la retención calculada.</description></item>
        ///       <item><description><c>Percentage</c>: Porcentaje de la retención aplicada.</description></item>
        ///       <item><description><c>PerUnit</c>: Valor retenido por unidad (cuando aplica).</description></item>
        ///     </list>
        ///   </description></item>
        /// </list>
        /// </param>
        /// <remarks>
        /// - Si no existen detalles, se genera un subtotal con valores en cero para cumplir la estructura requerida.  
        /// - Construye instancias de <see cref="TaxTotalType"/> y <see cref="TaxSubtotalType"/> con base en los datos de la retención.  
        /// - Los valores de <c>TaxableAmount</c>, <c>BaseUnitMeasure</c>, <c>PerUnitAmount</c> y <c>Percent</c> se asignan de forma condicional según las reglas de negocio.  
        /// </remarks>
        protected void AddSummaryTaxWithheld(DocumentTax summary)
        {
            var list = Invoice.WithholdingTaxTotal != null ? Invoice.WithholdingTaxTotal.ToList() : new List<TaxTotalType>();

            var withholdingTaxTotal = new TaxTotalType
            {
                TaxAmount = new TaxAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = summary.Amount
                }
            };

            var details = new List<TaxSubtotalType>();

            var taxSubtotal = new TaxSubtotalType
            {
                TaxableAmount = summary.TaxBase <= 0M && summary.Amount > 0M ? null : new TaxableAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = summary.TaxBase
                },
                TaxAmount = new TaxAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = summary.Amount
                },
                BaseUnitMeasure = summary.Amount <= 0M || summary.Percentage > 0M || summary.TaxBase > 0M ? null : new BaseUnitMeasureType
                {
                    unitCode = "NIU",
                    Value = 1M
                },
                PerUnitAmount = summary.Amount <= 0M || summary.Percentage > 0M || summary.TaxBase > 0M ? null : new PerUnitAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = summary.PerUnit
                },
                TaxCategory = new TaxCategoryType
                {
                    Percent = summary.Percentage <= 0M && summary.TaxBase <= 0M && summary.Amount > 0M ? null : new PercentType1 { Value = summary.Percentage },
                    TaxScheme = new TaxSchemeType
                    {
                        ID = new IDType { Value = summary.IdTypeTaxNavigation.Code },
                        Name = new NameType1 { Value = summary.IdTypeTaxNavigation.Name }
                    }
                }
            };

            details.Add(taxSubtotal);

            withholdingTaxTotal.TaxSubtotal = details.ToArray();

            list.Add(withholdingTaxTotal);

            Invoice.WithholdingTaxTotal = list.ToArray();
        }

        /// <summary>
        /// Agrega a la factura un resumen de impuestos, diferenciando entre
        /// impuestos normales y retenciones.
        /// </summary>
        /// <param name="summary">
        /// Objeto que contiene la información del impuesto o retención, incluyendo:
        /// <list type="bullet">
        ///   <item><description><c>Retenido</c>: Indica si se trata de una retención (<c>true</c>) o de un impuesto normal (<c>false</c>).</description></item>
        ///   <item><description><c>Amount</c>: Valor total del impuesto o retención.</description></item>
        ///   <item><description><c>Type.Code</c>: Código que identifica el tipo de impuesto o retención.</description></item>
        ///   <item><description><c>Type.Name</c>: Nombre o descripción del impuesto o retención.</description></item>
        ///   <item><description><c>Details</c>: Lista de detalles que especifican base, porcentaje, monto y cálculo del impuesto.</description></item>
        /// </list>
        /// </param>
        /// <returns>
        /// Devuelve la instancia actual de <see cref="InvoiceBuilder"/> 
        /// para permitir el encadenamiento de métodos (fluidez).
        /// </returns>
        /// <remarks>
        /// - Si <c>summary.Retenido</c> es <c>true</c>, delega en <see cref="AddSummaryTaxWithheld"/>.  
        /// - Si es <c>false</c>, delega en <see cref="AddSummaryNormalTax"/>.  
        /// - Actúa como fachada para unificar el registro de impuestos y retenciones.  
        /// </remarks>
        public InvoiceBuilder AddTaxSummary(DocumentTax summary)
        {
            if ((bool)summary.IdTypeTaxNavigation.IsTaxWithholding)
            {
                AddSummaryTaxWithheld(summary);
            }
            else
            {
                AddSummaryNormalTax(summary);
            }

            return this;
        }

        /// <summary>
        /// Configura los totales monetarios de la factura electrónica (UBL)
        /// a partir de la información consolidada en un objeto <see cref="Totals"/>.
        /// </summary>
        /// <param name="totals">
        /// Objeto que agrupa los valores monetarios de la factura, incluyendo:
        /// <list type="bullet">
        ///   <item><description><c>GrossValue</c>: Valor bruto de los ítems sin impuestos.</description></item>
        ///   <item><description><c>TaxableBase</c>: Base imponible (valor sujeto a impuestos).</description></item>
        ///   <item><description><c>GrossValueWithTaxes</c>: Valor total incluyendo impuestos.</description></item>
        ///   <item><description><c>Discounts</c>: Total de descuentos aplicados. Si es menor o igual a cero, no se incluye.</description></item>
        ///   <item><description><c>Charges</c>: Total de recargos aplicados. Si es menor o igual a cero, no se incluye.</description></item>
        ///   <item><description><c>AdvancePayment</c>: Pagos anticipados realizados.</description></item>
        ///   <item><description><c>TotalPayable</c>: Importe final a pagar por el comprador.</description></item>
        /// </list>
        /// </param>
        /// <returns>
        /// Devuelve la instancia actual de <see cref="InvoiceBuilder"/> 
        /// para permitir el encadenamiento de métodos (fluidez).
        /// </returns>
        /// <remarks>
        /// - Asigna valores a <see cref="Invoice.LegalMonetaryTotal"/> conforme al estándar UBL.  
        /// - Omite los nodos de descuentos (<c>AllowanceTotalAmount</c>) y recargos (<c>ChargeTotalAmount</c>) 
        ///   si sus valores son menores o iguales a cero.  
        /// - Garantiza que todos los montos utilicen la misma moneda declarada en <c>Invoice.DocumentCurrencyCode</c>.  
        /// </remarks>
        public InvoiceBuilder WithTotals(TotalsDTO totals)
        {
            Invoice.LegalMonetaryTotal = new MonetaryTotalType
            {
                LineExtensionAmount = new LineExtensionAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = totals.GrossValue
                },
                TaxExclusiveAmount = new TaxExclusiveAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = totals.TaxableBase
                },
                TaxInclusiveAmount = new TaxInclusiveAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = totals.GrossValueWithTaxes
                },
                AllowanceTotalAmount = totals.Discounts <= 0M ? null : new AllowanceTotalAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = totals.Discounts
                },
                ChargeTotalAmount = totals.Charges <= 0M ? null : new ChargeTotalAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = totals.Charges
                },
                PrepaidAmount = new PrepaidAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = totals.AdvancePayment
                },
                PayableAmount = new PayableAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = totals.TotalPayable
                }
            };

            return this;
        }


        /// <summary>
        /// Agrega una nueva línea de detalle a la factura en construcción a partir de un objeto <see cref="DocumentDetail"/>.
        /// </summary>
        /// <param name="invoiceDetail">
        /// Objeto que contiene la información del producto o servicio facturado, incluyendo cantidades, precios,
        /// impuestos, descuentos, cargos adicionales y datos de identificación.
        /// </param>
        /// <returns>
        /// Devuelve la misma instancia de <see cref="InvoiceBuilder"/> para permitir el encadenamiento de métodos (patrón Fluent).
        /// </returns>
        /// <remarks>
        /// Este método:
        /// <list type="bullet">
        ///   <item>
        ///     Crea una instancia de <see cref="InvoiceLineType"/> que representa la línea de factura.
        ///   </item>
        ///   <item>
        ///     Asigna el identificador de línea y notas asociadas.
        ///   </item>
        ///   <item>
        ///     Calcula cantidades, precios unitarios y totales, incluyendo si es gratuito o no (<c>FreeOfChargeIndicator</c>).
        ///   </item>
        ///   <item>
        ///     Establece referencias de precios alternativos (cuando el precio total es 0).
        ///   </item>
        ///   <item>
        ///     Crea la información del producto (<c>Item</c>): descripción, marca, modelo, código de producto,
        ///     e información del proveedor de contenido cuando aplica.
        ///   </item>
        ///   <item>
        ///     Agrega información de precios unitarios (<c>Price</c>), incluyendo moneda y cantidad base.
        ///   </item>
        ///   <item>
        ///     Procesa cargos (<c>InvoiceDetailCharges</c>) y descuentos (<c>InvoiceDetailDiscounts</c>),
        ///     generando objetos de tipo <see cref="AllowanceChargeType"/>.
        ///   </item>
        ///   <item>
        ///     Procesa impuestos (<c>InvoiceDetailTaxes</c>), diferenciando entre impuestos normales y retenciones,
        ///     creando listas de <see cref="TaxTotalType"/>.
        ///   </item>
        ///   <item>
        ///     Finalmente, agrega la línea a la colección de la factura (<c>Invoice.InvoiceLine</c>)
        ///     y actualiza el número total de líneas (<c>LineCountNumeric</c>).
        ///   </item>
        /// </list>
        /// </remarks>
        public InvoiceBuilder AddLine(DocumentDetail documentDetail)
        {
            var list = Invoice.InvoiceLine != null ? Invoice.InvoiceLine.ToList() : new List<InvoiceLineType>();

            var line = new InvoiceLineType
            {
                ID = new IDType { Value = (list.Count + 1).ToString() },
                Note = documentDetail.Annotation == null ? null : new NoteType[]
                {
                    new NoteType { Value = documentDetail.Annotation }
                },
                InvoicedQuantity = new InvoicedQuantityType
                {
                    unitCode = documentDetail.DocumentDetailTaxes.Count > 0 && documentDetail.DocumentDetailTaxes.ToArray()[0].PerUnit > 0M ? "NIU" : "EA",
                    Value = documentDetail.Quantity
                },
                LineExtensionAmount = new LineExtensionAmountType
                {
                    currencyID = Invoice.DocumentCurrencyCode.Value,
                    Value = documentDetail.TotalPrice
                },
                FreeOfChargeIndicator = new FreeOfChargeIndicatorType { Value = documentDetail.TotalPrice <= 0M },
                PricingReference = documentDetail.TotalPrice > 0 ? null : new PricingReferenceType
                {
                    AlternativeConditionPrice = new PriceType[]
                    {
                        new PriceType
                        {
                            PriceAmount = new PriceAmountType
                            {
                                currencyID = Invoice.DocumentCurrencyCode.Value,
                                Value = documentDetail.ActuaUnitPrice
                            },
                            PriceTypeCode = new PriceTypeCodeType { Value = documentDetail.IdTypeCodeActualPriceNavigation.Code }
                        }
                    }
                },
                Item = new ItemType
                {
                    Description = new DescriptionType[] { new DescriptionType { Value = documentDetail.ProductDescription } },
                    BrandName = Invoice.InvoiceTypeCode.Value != TypeDocumentStatic.FACTURA_EXPORTACION ? null : new BrandNameType[]
                    {
                        new BrandNameType { Value = documentDetail.ProductBrand }
                    },
                    ModelName = Invoice.InvoiceTypeCode.Value != TypeDocumentStatic.FACTURA_EXPORTACION ? null : new ModelNameType[]
                    {
                        new ModelNameType { Value = documentDetail.ProductModel }
                    },
                    StandardItemIdentification = documentDetail.ProductCode == null ? null : new ItemIdentificationType
                    {
                        ID = new IDType
                        {
                            schemeID = documentDetail.IdTypeProductCodeNavigation.Identifier,
                            schemeName = documentDetail.IdTypeProductCodeNavigation.Name,
                            schemeAgencyID = documentDetail.IdTypeProductCodeNavigation.Code,
                            Value = documentDetail.ProductCode
                        }
                    },
                    InformationContentProviderParty = documentDetail.NitMandante == null ? null : new PartyType
                    {
                        PowerOfAttorney = new PowerOfAttorneyType[]
                        {
                            new PowerOfAttorneyType
                            {
                                AgentParty = new PartyType
                                {
                                    PartyIdentification = new PartyIdentificationType[]
                                    {
                                        new PartyIdentificationType
                                        {
                                            ID = new IDType
                                            {
                                                Value = documentDetail.NitMandante,
                                                schemeAgencyID = "195",
                                                schemeAgencyName = "CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)",
                                                schemeID = documentDetail.NitMandante.CalcularDV().ToString(),
                                                schemeName = "31"
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                },
                Price = new PriceType
                {
                    PriceAmount = new PriceAmountType
                    {
                        currencyID = Invoice.DocumentCurrencyCode.Value,
                        Value = (decimal)documentDetail.UnitPrice
                    },
                    BaseQuantity = new BaseQuantityType
                    {
                        unitCode = documentDetail.DocumentDetailTaxes.Count > 0 && documentDetail.DocumentDetailTaxes.ToArray()[0].PerUnit > 0M ? "NIU" : "EA",
                        Value = documentDetail.Quantity
                    }
                }
            };

            var allowanceChargeList = new List<AllowanceChargeType>();
            if (documentDetail.DocumentDetailCharges.Count > 0)
            {
                foreach (var cargo in documentDetail.DocumentDetailCharges)
                {
                    var charge = new AllowanceChargeType
                    {
                        ID = new IDType { Value = "1" },
                        ChargeIndicator = new ChargeIndicatorType { Value = true },
                        AllowanceChargeReason = new AllowanceChargeReasonType[]
                        {
                            new AllowanceChargeReasonType { Value = cargo.IdTypeDetailedChargeNavigation.Name}
                        },
                        MultiplierFactorNumeric = cargo.Percentage <= 0M && cargo.ChargeBase <= 0M ? null : new MultiplierFactorNumericType { Value = cargo.Percentage },
                        Amount = new AmountType2
                        {
                            currencyID = Invoice.DocumentCurrencyCode.Value,
                            Value = cargo.Amount
                        },
                        BaseAmount = cargo.ChargeBase <= 0M ? null : new BaseAmountType
                        {
                            currencyID = Invoice.DocumentCurrencyCode.Value,
                            Value = cargo.ChargeBase
                        }
                    };

                    allowanceChargeList.Add(charge);
                }
            }
            if (documentDetail.DocumentDetailDiscounts.Count > 0)
            {
                foreach (var descuento in documentDetail.DocumentDetailDiscounts)
                {
                    var allowance = new AllowanceChargeType
                    {
                        ID = new IDType { Value = "1" },
                        ChargeIndicator = new ChargeIndicatorType { Value = false },
                        AllowanceChargeReasonCode = new AllowanceChargeReasonCodeType { Value = descuento.IdTypeDiscountNavigation.Code },
                        AllowanceChargeReason = new AllowanceChargeReasonType[]
                        {
                            new AllowanceChargeReasonType { Value = descuento.IdTypeDiscountNavigation.Name }
                        },
                        MultiplierFactorNumeric = descuento.Percentage <= 0M && descuento.DiscountBase <= 0M ? null : new MultiplierFactorNumericType { Value = descuento.Percentage },
                        Amount = new AmountType2
                        {
                            currencyID = Invoice.DocumentCurrencyCode.Value,
                            Value = descuento.Amount
                        },
                        BaseAmount = descuento.DiscountBase <= 0M ? null : new BaseAmountType
                        {
                            currencyID = Invoice.DocumentCurrencyCode.Value,
                            Value = descuento.DiscountBase
                        }
                    };

                    allowanceChargeList.Add(allowance);
                }
            }
            line.AllowanceCharge = allowanceChargeList.ToArray();

            if (documentDetail.DocumentDetailTaxes.Count > 0)
            {
                var listTaxtTotal = new List<TaxTotalType>();
                var listWithholdingTaxTotal = new List<TaxTotalType>();

                foreach (var impuesto in documentDetail.DocumentDetailTaxes)
                {
                    if (impuesto.IdTypeTaxNavigation.IsTaxWithholding == false)
                    {
                        var taxTotal = new TaxTotalType
                        {
                            TaxAmount = new TaxAmountType
                            {
                                currencyID = Invoice.DocumentCurrencyCode.Value,
                                Value = impuesto.Amount
                            },
                            TaxSubtotal = new TaxSubtotalType[]
                            {
                                new TaxSubtotalType
                                {
                                    TaxableAmount = impuesto.TaxBase <= 0M && impuesto.Amount > 0M ? null : new TaxableAmountType
                                    {
                                        currencyID = Invoice.DocumentCurrencyCode.Value,
                                        Value = impuesto.TaxBase
                                    },
                                    TaxAmount = new TaxAmountType
                                    {
                                        currencyID = Invoice.DocumentCurrencyCode.Value,
                                        Value = impuesto.Amount
                                    },
                                    BaseUnitMeasure = impuesto.Amount <= 0M || impuesto.Percentage > 0M  || impuesto.TaxBase > 0M ? null : new BaseUnitMeasureType
                                    {
                                        unitCode = "NIU",
                                        Value = 1M
                                    },
                                    PerUnitAmount = impuesto.Amount <= 0M || impuesto.Percentage > 0M || impuesto.TaxBase > 0M ? null : new PerUnitAmountType
                                    {
                                        currencyID = Invoice.DocumentCurrencyCode.Value,
                                        Value = impuesto.PerUnit
                                    },
                                    TaxCategory = new TaxCategoryType
                                    {
                                        Percent = impuesto.Percentage <= 0M && impuesto.TaxBase <= 0M && impuesto.Amount > 0M ? null : new PercentType1 { Value = impuesto.Percentage },
                                        TaxScheme = new TaxSchemeType
                                        {
                                           ID = new IDType { Value = impuesto.IdTypeTaxNavigation.Code },
                                            Name = new NameType1 { Value = impuesto.IdTypeTaxNavigation.Name }
                                        }
                                    }
                                }
                            }
                        };

                        listTaxtTotal.Add(taxTotal);
                    }
                    else
                    {
                        var withholdingTaxTotal = new TaxTotalType
                        {
                            TaxAmount = new TaxAmountType
                            {
                                currencyID = Invoice.DocumentCurrencyCode.Value,
                                Value = impuesto.Amount
                            },
                            TaxSubtotal = new TaxSubtotalType[]
                            {
                                new TaxSubtotalType
                                {
                                    TaxableAmount = impuesto.TaxBase <= 0M && impuesto.Amount > 0M ? null : new TaxableAmountType
                                    {
                                        currencyID = Invoice.DocumentCurrencyCode.Value,
                                        Value = impuesto.TaxBase
                                    },
                                    TaxAmount = new TaxAmountType
                                    {
                                        currencyID = Invoice.DocumentCurrencyCode.Value,
                                        Value = impuesto.Amount
                                    },
                                    BaseUnitMeasure = impuesto.Amount <= 0M || impuesto.Percentage > 0M || impuesto.TaxBase > 0M ? null : new BaseUnitMeasureType
                                    {
                                        unitCode = "NIU",
                                        Value = 1M
                                    },
                                    PerUnitAmount = impuesto.Amount <= 0M || impuesto.Percentage > 0M || impuesto.TaxBase > 0M ? null : new PerUnitAmountType
                                    {
                                        currencyID = Invoice.DocumentCurrencyCode.Value,
                                        Value = impuesto.PerUnit
                                    },
                                    TaxCategory = new TaxCategoryType
                                    {
                                        Percent = impuesto.Percentage <= 0M && impuesto.TaxBase <= 0M && impuesto.Amount > 0M ? null : new PercentType1 { Value = impuesto.Percentage },
                                        TaxScheme = new TaxSchemeType
                                        {
                                            ID = new IDType { Value = impuesto.IdTypeTaxNavigation.Code },
                                            Name = new NameType1 { Value = impuesto.IdTypeTaxNavigation.Name }
                                        }
                                    }
                                }
                            }
                        };

                        listWithholdingTaxTotal.Add(withholdingTaxTotal);
                    }
                }

                line.TaxTotal = listTaxtTotal.ToArray();
                line.WithholdingTaxTotal = listWithholdingTaxTotal.ToArray();
            }

            list.Add(line);

            Invoice.InvoiceLine = list.ToArray();

            Invoice.LineCountNumeric = new LineCountNumericType { Value = list.Count };

            return this;
        }

        /// <summary>
        /// Asigna el CUFE o CUDE a la factura en construcción, de acuerdo con el tipo de documento.
        /// </summary>
        /// <param name="technicalCode">
        /// Código técnico asignado por la DIAN, utilizado para la generación del CUFE.
        /// </param>
        /// <param name="pinSoftware">
        /// PIN del software autorizado, utilizado en casos de facturación de contingencia.
        /// </param>
        /// <param name="TestEnvironmentCode">
        /// Código que identifica el ambiente de pruebas de la DIAN.
        /// </param>
        /// <returns>
        /// Devuelve la misma instancia de <see cref="InvoiceBuilder"/> para permitir el encadenamiento de métodos.
        /// </returns>
        /// <remarks>
        /// Este método:
        /// <list type="bullet">
        ///   <item>Determina el algoritmo de seguridad a usar (<c>CUFE_SHA384</c> o <c>CUDE_SHA384</c>) según el tipo de factura.</item>
        ///   <item>Genera el valor del CUFE/CUDE llamando a <see cref="CrearCUFE"/>.</item>
        ///   <item>Construye la URL del código QR dependiendo si el documento se genera en ambiente de pruebas o de producción.</item>
        ///   <item>Reemplaza el marcador <c>{{QR_CODE_VALUE}}</c> en la extensión UBL con la URL generada del QR.</item>
        /// </list>
        /// </remarks>
        public InvoiceBuilder AssignCUFE(string technicalCode, string pinSoftware, out string cufe)
        {
            var algoritmo = Invoice.InvoiceTypeCode.Value != TypeDocumentStatic.FACTURA_CONTINGENCIA_FACTURADOR &&
                Invoice.InvoiceTypeCode.Value != TypeDocumentStatic.FACTURA_CONTINGENCIA_DIAN ? UUIDSecurityAlgorithmStatic.CUFE_SHA384 : UUIDSecurityAlgorithmStatic.CUDE_SHA384;

            cufe = CreateCUFE(Invoice, technicalCode, pinSoftware);

            Invoice.UUID = new UUIDType
            {
                schemeID = Invoice.ProfileExecutionID.Value,
                schemeName = algoritmo,
                Value = cufe
            };

            var qrCodeValue = "https://catalogo-vpfe.dian.gov.co/document/searchqr?documentkey=" + Invoice.UUID.Value;
            if (Invoice.ProfileExecutionID.Value == TypeOfEnvironmentStatic.PRUEBAS)
                qrCodeValue = "https://catalogo-vpfe-hab.dian.gov.co/document/searchqr?documentkey=" + Invoice.UUID.Value;

            var ublExtension = Invoice.UBLExtensions[0] as UBLExtensionType;
            ublExtension.ExtensionContent.Any.InnerXml = ublExtension.ExtensionContent.Any.InnerXml.Replace("{{QR_CODE_VALUE}}", qrCodeValue);

            return this;
        }

        /// <summary>
        /// Genera el valor hash del CUFE (o CUDE en facturación de contingencia) para una factura electrónica.
        /// </summary>
        /// <param name="invoice">
        /// Instancia de <see cref="InvoiceType"/> que contiene toda la información del documento electrónico.
        /// </param>
        /// <param name="claveTecnica">
        /// Clave técnica asignada por la DIAN, requerida para la construcción del CUFE.
        /// </param>
        /// <param name="pinSoftware">
        /// PIN del software autorizado, utilizado únicamente para facturas de contingencia.
        /// </param>
        /// <returns>
        /// Una cadena en formato hexadecimal minúscula que representa el hash SHA-384 generado.
        /// </returns>
        /// <exception cref="NotSupportedException">
        /// Se lanza si el tipo de factura no es válido o no está soportado.
        /// </exception>
        /// <remarks>
        /// Este método:
        /// <list type="bullet">
        ///   <item>Valida que el tipo de factura sea soportado por la DIAN (venta nacional, exportación o contingencia).</item>
        ///   <item>Concatena los valores exigidos por la DIAN: número de factura, fecha, hora, valor bruto, impuestos (IVA, INC, retención), total a pagar, NIT del emisor y adquiriente.</item>
        ///   <item>Agrega la clave técnica o el PIN del software según corresponda.</item>
        ///   <item>Incluye el ambiente de ejecución (producción o pruebas).</item>
        ///   <item>Aplica el algoritmo <c>SHA-384</c> sobre la cadena y devuelve el hash resultante en minúsculas.</item>
        /// </list>
        /// </remarks>
        public string CreateCUFE(InvoiceType invoice, string claveTecnica, string pinSoftware)
        {
            if (invoice.InvoiceTypeCode.Value != TypeDocumentStatic.FACTURA_VENTA_NACIONAL &&
                invoice.InvoiceTypeCode.Value != TypeDocumentStatic.FACTURA_CONTINGENCIA_FACTURADOR &&
                invoice.InvoiceTypeCode.Value != TypeDocumentStatic.FACTURA_CONTINGENCIA_DIAN &&
                invoice.InvoiceTypeCode.Value != TypeDocumentStatic.FACTURA_EXPORTACION)
            {
                throw new NotSupportedException("Tipo de factura desconocido.");
            }

            var NumFac = invoice.ID.Value;
            var FecFac = invoice.IssueDate.Value.ToString("yyyy-MM-dd");
            var HorFac = invoice.IssueTime.Value;
            var ValBru = invoice.LegalMonetaryTotal.LineExtensionAmount.Value.ToString("0.00").Replace(",", ".");
            var CodImp1 = "01";
            var ValImp1 = 0M;
            if (invoice.TaxTotal != null)
            {
                foreach (var tax in invoice.TaxTotal)
                {
                    if (tax.TaxSubtotal[0].TaxCategory.TaxScheme.ID.Value == "01")
                        ValImp1 += tax.TaxAmount.Value;
                }
            }
            var StrValImp1 = ValImp1.ToString("0.00").Replace(",", ".");
            var CodImp2 = "04";
            var ValImp2 = 0M;
            if (invoice.TaxTotal != null)
            {
                foreach (var tax in invoice.TaxTotal)
                {
                    if (tax.TaxSubtotal[0].TaxCategory.TaxScheme.ID.Value == "04")
                        ValImp2 += tax.TaxAmount.Value;
                }
            }
            var StrValImp2 = ValImp2.ToString("0.00").Replace(",", ".");
            var CodImp3 = "03";
            var ValImp3 = 0M;
            if (invoice.TaxTotal != null)
            {
                foreach (var tax in invoice.TaxTotal)
                {
                    if (tax.TaxSubtotal[0].TaxCategory.TaxScheme.ID.Value == "03")
                        ValImp3 += tax.TaxAmount.Value;
                }
            }
            var StrValImp3 = ValImp3.ToString("0.00").Replace(",", ".");
            var ValPag = invoice.LegalMonetaryTotal.PayableAmount.Value.ToString("0.00").Replace(",", ".");
            var NitOFE = invoice.AccountingSupplierParty.Party.PartyTaxScheme[0].CompanyID.Value;
            var NumAdq = invoice.AccountingCustomerParty[0].Party.PartyTaxScheme[0].CompanyID.Value;
            var ClTec = claveTecnica;
            var tipAmb = invoice.ProfileExecutionID.Value;

            string cadena = NumFac + FecFac + HorFac + ValBru + CodImp1 + StrValImp1 +
                CodImp2 + StrValImp2 + CodImp3 + StrValImp3 + ValPag + NitOFE + NumAdq;

            if (invoice.InvoiceTypeCode.Value != TypeDocumentStatic.FACTURA_CONTINGENCIA_FACTURADOR &&
                invoice.InvoiceTypeCode.Value != TypeDocumentStatic.FACTURA_CONTINGENCIA_DIAN)
            {
                cadena += ClTec;
            }
            else
            {
                cadena += pinSoftware;
            }

            cadena += tipAmb;

            using (var sha384Hash = SHA384.Create())
            {
                var sourceBytes = Encoding.UTF8.GetBytes(cadena);
                var hashBytes = sha384Hash.ComputeHash(sourceBytes);
                var hash = BitConverter.ToString(hashBytes).Replace("-", string.Empty);

                return hash.ToLower();
            }
        }

        /// <summary>
        /// Genera el texto que debe ser codificado en el código QR de la factura electrónica.
        /// </summary>
        /// <param name="TestEnvironmentCode">
        /// Código que identifica el ambiente de pruebas de la DIAN.  
        /// Si coincide con el valor de <c>ProfileExecutionID</c> de la factura, 
        /// el enlace QR generado apuntará al ambiente de habilitación.
        /// </param>
        /// <returns>
        /// Una cadena de texto con los campos exigidos por la DIAN para el código QR, incluyendo:
        /// <list type="bullet">
        ///   <item><c>NumFac</c>: Número de factura.</item>
        ///   <item><c>FecFac</c>: Fecha de emisión.</item>
        ///   <item><c>HorFac</c>: Hora de emisión con zona horaria.</item>
        ///   <item><c>NitFac</c>: NIT del emisor.</item>
        ///   <item><c>DocAdq</c>: NIT o documento del adquiriente.</item>
        ///   <item><c>ValFac</c>: Valor bruto de la factura.</item>
        ///   <item><c>ValIva</c>: Total del IVA.</item>
        ///   <item><c>ValOtroIm</c>: Total de otros impuestos diferentes al IVA.</item>
        ///   <item><c>ValTolFac</c>: Valor total a pagar.</item>
        ///   <item><c>CUFE</c>: Código Único de Factura Electrónica generado.</item>
        ///   <item><c>QRCode</c>: URL para validación en el catálogo DIAN (producción o pruebas).</item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// El formato generado sigue la estructura exigida por la DIAN para facturación electrónica.
        /// Este texto se usa normalmente como entrada para generar la imagen del QR impreso en la representación gráfica de la factura.
        /// </remarks>
        public string GenerateQRText(string TestEnvironmentCode)
        {
            var NumFac = Invoice.ID.Value;
            var FecFac = Invoice.IssueDate.Value.ToString("yyyy-MM-dd");
            var HorFac = Invoice.IssueDate.Value.ToString("HH:mm:ss") + "-05:00";
            var NitFac = Invoice.AccountingSupplierParty.Party.PartyTaxScheme[0].CompanyID.Value;
            var DocAdq = Invoice.AccountingCustomerParty[0].Party.PartyTaxScheme[0].CompanyID.Value;
            var ValFac = Invoice.LegalMonetaryTotal.LineExtensionAmount.Value.ToString("0.00");
            var ValIva = 0M;
            foreach (var tax in Invoice.TaxTotal ?? new TaxTotalType[] { })
            {
                if (tax.TaxSubtotal[0].TaxCategory.TaxScheme.ID.Value == "01")
                    ValIva += tax.TaxAmount.Value;
            }
            var StrValIva = ValIva.ToString("0.00");
            var ValOtroIm = 0M;
            foreach (var tax in Invoice.TaxTotal ?? new TaxTotalType[] { })
            {
                if (tax.TaxSubtotal[0].TaxCategory.TaxScheme.ID.Value != "01")
                    ValOtroIm += tax.TaxAmount.Value;
            }
            var StrValOtroIm = ValOtroIm.ToString("0.00");
            var StrValTolFac = Invoice.LegalMonetaryTotal.PayableAmount.Value.ToString("0.00");
            var CUFE = Invoice.UUID.Value;

            var qrCodeValue = "https://catalogo-vpfe.dian.gov.co/document/searchqr?documentkey=" + Invoice.UUID.Value;
            if (Invoice.ProfileExecutionID.Value == TestEnvironmentCode)
                qrCodeValue = "https://catalogo-vpfe-hab.dian.gov.co/document/searchqr?documentkey=" + Invoice.UUID.Value;

            string ret = "NumFac: " + NumFac + "\r\n" +
                "FecFac: " + FecFac + "\r\n" +
                "HorFac: " + HorFac + "\r\n" +
                "NitFac: " + NitFac + "\r\n" +
                "DocAdq: " + DocAdq + "\r\n" +
                "ValFac: " + ValFac + "\r\n" +
                "ValIva: " + StrValIva + "\r\n" +
                "ValOtroIm: " + StrValOtroIm + "\r\n" +
                "ValTolFac: " + StrValTolFac + "\r\n" +
                "CUFE: " + CUFE + "\r\n" +
                "QRCode: " + qrCodeValue;

            return ret;
        }

        public string GenerateQRText2(string TestEnvironmentCode)
        {
            var NumFac = Invoice.ID.Value;
            var FecFac = Invoice.IssueDate.Value.ToString("yyyy-MM-dd");
            var HorFac = Invoice.IssueDate.Value.ToString("HH:mm:ss") + "-05:00";
            var NitFac = Invoice.AccountingSupplierParty.Party.PartyTaxScheme[0].CompanyID.Value;
            var DocAdq = Invoice.AccountingCustomerParty[0].Party.PartyTaxScheme[0].CompanyID.Value;
            var ValFac = Invoice.LegalMonetaryTotal.LineExtensionAmount.Value.ToString("0.00");
            var ValIva = 0M;
            foreach (var tax in Invoice.TaxTotal ?? new TaxTotalType[] { })
            {
                if (tax.TaxSubtotal[0].TaxCategory.TaxScheme.ID.Value == "01")
                    ValIva += tax.TaxAmount.Value;
            }
            var StrValIva = ValIva.ToString("0.00");
            var ValOtroIm = 0M;
            foreach (var tax in Invoice.TaxTotal ?? new TaxTotalType[] { })
            {
                if (tax.TaxSubtotal[0].TaxCategory.TaxScheme.ID.Value != "01")
                    ValOtroIm += tax.TaxAmount.Value;
            }
            var StrValOtroIm = ValOtroIm.ToString("0.00");
            var StrValTolFac = Invoice.LegalMonetaryTotal.PayableAmount.Value.ToString("0.00");
            var CUFE = Invoice.UUID.Value;

            var qrCodeValue = "https://catalogo-vpfe.dian.gov.co/document/searchqr?documentkey=" + Invoice.UUID.Value;
            if (Invoice.ProfileExecutionID.Value == TestEnvironmentCode)
                qrCodeValue = "https://catalogo-vpfe-hab.dian.gov.co/document/searchqr?documentkey=" + Invoice.UUID.Value;

            string ret =  qrCodeValue;

            return ret;
        }

        /// <summary>
        /// Obtiene la instancia completa del objeto <see cref="InvoiceType"/> que representa la factura en construcción.
        /// </summary>
        /// <returns>
        /// Devuelve el objeto <see cref="InvoiceType"/> actual con todos los datos asignados hasta el momento.
        /// </returns>
        /// <remarks>
        /// Este método es útil para acceder directamente al modelo de factura generado, por ejemplo,
        /// para serialización, validación o envío a la DIAN.
        /// </remarks>
        public InvoiceType Get()
        {
            return Invoice;
        }


    }


}
