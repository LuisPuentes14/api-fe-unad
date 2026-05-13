using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Statics
{
    public static class MessagesStatic
    {
        // Comunicación externa
        public const string ERROR_COMUNICATION_DIAN =
            "No fue posible establecer comunicación con la DIAN.";

        // Ubicación
        public const string COUNTRY_NOT_VALID =
            "Código de país no válido.";
        public const string STATE_NOT_VALID =
            "Código de departamento no válido.";
        public const string CITY_NOT_VALID =
            "Código de ciudad no válido.";

        // Identificación y tipos generales
        public const string TYPE_IDENTIFICATION_NOT_VALID =
            "Código de tipo de identificación no válido.";
        public const string TYPE_CONTRIBUTOR_NOT_VALID =
            "Código de tipo de contribuyente no válido.";
        public const string TYPE_TAX_REGIME_NOT_VALID =
            "Código de régimen tributario no válido.";
        public const string TYPE_FISCAL_RESPONSIBILITY_NOT_VALID =
            "Código de responsabilidad fiscal no válido.";

        // Documentos y ambiente
        public const string TYPE_DOCUMENT_NOT_VALID =
            "Código de tipo de documento no válido.";
        public const string TYPE_ENVIRONMENT_NOT_VALID =
            "Código de ambiente no válido.";

        // Productos
        public const string TYPE_MEASURE_NOT_VALID =
            "Código de tipo de medida no válido.";
        public const string TYPE_ACTUAL_PRICE_NOT_VALID =
            "Código de tipo de precio actual no válido.";
        public const string TYPE_PRODUCT_NOT_VALID =
            "Código de tipo de producto no válido.";

        // Impuestos, cargos y descuentos
        public const string TYPE_TAX_NOT_VALID =
            "Código de impuesto no válido.";
        public const string TYPE_DETAILED_CHARGE_NOT_VALID =
            "Código de cargo no válido.";
        public const string TYPE_DISCOUNT_NOT_VALID =
            "Código de descuento no válido.";

        // Pagos
        public const string TYPE_PAYMENT_FORM_NOT_VALID =
            "Código de forma de pago no válido.";
        public const string TYPE_PAYMENT_METHOD_NOT_VALID =
            "Código de método de pago no válido.";

        // --- Nota crédito / documento de referencia ---

        public const string BUSINESS_NOT_FOUND =
            "Comercio no encontrado.";

        public const string DOCUMENT_REFERENCE_NOT_FOUND =
            "Documento de referencia no encontrado.";

        public const string CONCEPT_CREDIT_NOTE_NOT_VALID =
            "Concepto de nota crédito no válido.";

        public const string CREDIT_NOTE_TOTAL_GREATER_THAN_REFERENCE =
            "El valor total de la nota de crédito no puede ser mayor al valor pagado del documento de referencia.";

        public const string CREDIT_NOTE_TOTAL_MUST_MATCH_REFERENCE =
            "Para una nota de crédito por anulación de factura, el valor total debe ser exactamente igual al valor del documento de referencia.";
    }

}
