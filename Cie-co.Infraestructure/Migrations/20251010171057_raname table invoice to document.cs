using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class ranametableinvoicetodocument : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "charge_invoice");

            migrationBuilder.DropTable(
                name: "electronic_receipt");

            migrationBuilder.DropTable(
                name: "invoice_detail_charge");

            migrationBuilder.DropTable(
                name: "invoice_detail_discount");

            migrationBuilder.DropTable(
                name: "invoice_detail_tax");

            migrationBuilder.DropTable(
                name: "invoice_discount");

            migrationBuilder.DropTable(
                name: "invoice_pdf");

            migrationBuilder.DropTable(
                name: "invoice_xml");

            migrationBuilder.DropTable(
                name: "payment_invoice");

            migrationBuilder.DropTable(
                name: "response_dian_invoice");

            migrationBuilder.DropTable(
                name: "tax_invoice");

            migrationBuilder.DropTable(
                name: "invoice_detail");

            migrationBuilder.DropTable(
                name: "invoice");

            migrationBuilder.CreateTable(
                name: "documnet",
                columns: table => new
                {
                    id_document = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_business = table.Column<long>(type: "bigint", nullable: true),
                    inumber = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    cufe_cude = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    login = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    id_client = table.Column<long>(type: "bigint", nullable: true),
                    paid_amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    note = table.Column<string>(type: "text", nullable: true, defaultValueSql: "''::text"),
                    id_type_document = table.Column<long>(type: "bigint", nullable: false),
                    registration_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("document_pkey", x => x.id_document);
                    table.ForeignKey(
                        name: "document_id_type_document_fkey",
                        column: x => x.id_type_document,
                        principalTable: "type_document",
                        principalColumn: "id_type_document");
                });

            migrationBuilder.CreateTable(
                name: "document_charge",
                columns: table => new
                {
                    id_document_charge = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_document = table.Column<long>(type: "bigint", nullable: true),
                    id_type_detailed_charge = table.Column<long>(type: "bigint", nullable: true),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    charge_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("document_charge_pkey", x => x.id_document_charge);
                    table.ForeignKey(
                        name: "charge_document_id_document_fkey",
                        column: x => x.id_document,
                        principalTable: "documnet",
                        principalColumn: "id_document");
                    table.ForeignKey(
                        name: "charge_document_id_type_detailed_charge_fkey",
                        column: x => x.id_type_detailed_charge,
                        principalTable: "type_detailed_charge",
                        principalColumn: "id_type_detailed_charge");
                });

            migrationBuilder.CreateTable(
                name: "document_detail",
                columns: table => new
                {
                    id_document_detail = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_document = table.Column<long>(type: "bigint", nullable: true),
                    id_type_product_code = table.Column<long>(type: "bigint", nullable: false),
                    product_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    product_name = table.Column<string>(type: "text", nullable: true),
                    product_description = table.Column<string>(type: "text", nullable: true),
                    product_brand = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, defaultValueSql: "'UNKNOW_BRAND'::character varying"),
                    product_model = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, defaultValueSql: "'UNKNOW_MODEL'::character varying"),
                    id_type_measure = table.Column<long>(type: "bigint", nullable: true),
                    unit_price = table.Column<long>(type: "bigint", nullable: true),
                    actual_unit_price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    Id_type_code_actual_price = table.Column<long>(type: "bigint", nullable: true),
                    quantity = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    total_taxes = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    total_charges = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    total_discounts = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    total_price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    annotation = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    nit_mandante = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("document_detail_pkey", x => x.id_document_detail);
                    table.ForeignKey(
                        name: "document_detail_id_document_fkey",
                        column: x => x.id_document,
                        principalTable: "documnet",
                        principalColumn: "id_document");
                    table.ForeignKey(
                        name: "document_detail_id_type_code_actual_price_fkey",
                        column: x => x.Id_type_code_actual_price,
                        principalTable: "type_code_actual_price",
                        principalColumn: "id_type_code_actual_price");
                    table.ForeignKey(
                        name: "document_detail_id_type_measure_fkey",
                        column: x => x.id_type_measure,
                        principalTable: "type_measure",
                        principalColumn: "id_type_measure");
                    table.ForeignKey(
                        name: "document_detail_id_type_product_code_fkey",
                        column: x => x.id_type_product_code,
                        principalTable: "type_product_code",
                        principalColumn: "id_type_product_code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "document_discount",
                columns: table => new
                {
                    id_document_discount = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_document = table.Column<long>(type: "bigint", nullable: true),
                    id_type_discount = table.Column<long>(type: "bigint", nullable: true),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    discount_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("document_discount_pkey", x => x.id_document_discount);
                    table.ForeignKey(
                        name: "document_discount_id_document_fkey",
                        column: x => x.id_document,
                        principalTable: "documnet",
                        principalColumn: "id_document");
                    table.ForeignKey(
                        name: "document_discount_id_type_discount_fkey",
                        column: x => x.id_type_discount,
                        principalTable: "type_discount",
                        principalColumn: "id_type_discount");
                });

            migrationBuilder.CreateTable(
                name: "document_payment",
                columns: table => new
                {
                    id_document_payment = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_document = table.Column<long>(type: "bigint", nullable: true),
                    id_type_form_payment = table.Column<long>(type: "bigint", nullable: true),
                    id_type_payment_methods = table.Column<long>(type: "bigint", nullable: true),
                    paid_amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true, defaultValueSql: "0"),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    identifier = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("document_payment_pkey", x => x.id_document_payment);
                    table.ForeignKey(
                        name: "payment_document_id_document_fkey",
                        column: x => x.id_document,
                        principalTable: "documnet",
                        principalColumn: "id_document");
                    table.ForeignKey(
                        name: "payment_document_id_type_form_payment_fkey",
                        column: x => x.id_type_form_payment,
                        principalTable: "type_form_payment",
                        principalColumn: "id_type_form_payment");
                    table.ForeignKey(
                        name: "payment_document_id_type_payment_methods_fkey",
                        column: x => x.id_type_payment_methods,
                        principalTable: "type_payment_methods",
                        principalColumn: "id_type_payment_methods");
                });

            migrationBuilder.CreateTable(
                name: "document_pdf",
                columns: table => new
                {
                    id_document_pdf = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_document = table.Column<long>(type: "bigint", nullable: false),
                    pdf_bytes = table.Column<byte[]>(type: "bytea", nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("document_pdf_pkey", x => x.id_document_pdf);
                    table.ForeignKey(
                        name: "document_pdf_id_document_fkey",
                        column: x => x.id_document,
                        principalTable: "documnet",
                        principalColumn: "id_document",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "document_response_dian",
                columns: table => new
                {
                    id_document_response_dian = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_document = table.Column<long>(type: "bigint", nullable: false),
                    dian_response = table.Column<string>(type: "text", nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("document_response_dian_pkey", x => x.id_document_response_dian);
                    table.ForeignKey(
                        name: "document_response_dian_id_document_fkey",
                        column: x => x.id_document,
                        principalTable: "documnet",
                        principalColumn: "id_document",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "document_tax",
                columns: table => new
                {
                    id_document_tax = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_document = table.Column<long>(type: "bigint", nullable: true),
                    id_type_tax = table.Column<long>(type: "bigint", nullable: true),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    tax_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    per_unit = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("document_tax_pkey", x => x.id_document_tax);
                    table.ForeignKey(
                        name: "tax_document_id_document_fkey",
                        column: x => x.id_document,
                        principalTable: "documnet",
                        principalColumn: "id_document");
                    table.ForeignKey(
                        name: "tax_document_id_tax_document_fkey",
                        column: x => x.id_type_tax,
                        principalTable: "type_tax",
                        principalColumn: "id_type_tax");
                });

            migrationBuilder.CreateTable(
                name: "document_xml",
                columns: table => new
                {
                    id_document_xml = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_document = table.Column<long>(type: "bigint", nullable: false),
                    xml = table.Column<string>(type: "text", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("document_xml_pkey", x => x.id_document_xml);
                    table.ForeignKey(
                        name: "document_xml_id_document_fkey",
                        column: x => x.id_document,
                        principalTable: "documnet",
                        principalColumn: "id_document",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "document_detail_charge",
                columns: table => new
                {
                    id_document_detail_charge = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_document_detail = table.Column<long>(type: "bigint", nullable: true),
                    id_type_detailed_charge = table.Column<long>(type: "bigint", nullable: true),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    charge_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("document_detail_charge_pkey", x => x.id_document_detail_charge);
                    table.ForeignKey(
                        name: "document_detail_charge_id_document_detail_fkey",
                        column: x => x.id_document_detail,
                        principalTable: "document_detail",
                        principalColumn: "id_document_detail");
                    table.ForeignKey(
                        name: "document_detail_charge_id_type_detailed_charge_fkey",
                        column: x => x.id_type_detailed_charge,
                        principalTable: "type_detailed_charge",
                        principalColumn: "id_type_detailed_charge");
                });

            migrationBuilder.CreateTable(
                name: "document_detail_discount",
                columns: table => new
                {
                    id_document_detail_discount = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_document_detail = table.Column<long>(type: "bigint", nullable: true),
                    id_type_discount = table.Column<long>(type: "bigint", nullable: true),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    discount_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("document_detail_discount_pkey", x => x.id_document_detail_discount);
                    table.ForeignKey(
                        name: "document_detail_discount_id_document_detail_fkey",
                        column: x => x.id_document_detail,
                        principalTable: "document_detail",
                        principalColumn: "id_document_detail");
                    table.ForeignKey(
                        name: "document_detail_discount_id_type_discount_fkey",
                        column: x => x.id_type_discount,
                        principalTable: "type_discount",
                        principalColumn: "id_type_discount");
                });

            migrationBuilder.CreateTable(
                name: "document_detail_tax",
                columns: table => new
                {
                    id_document_detail_tax = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_document_detail = table.Column<long>(type: "bigint", nullable: true),
                    id_type_tax = table.Column<long>(type: "bigint", nullable: true),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    tax_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    per_unit = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("document_detail_tax_pkey", x => x.id_document_detail_tax);
                    table.ForeignKey(
                        name: "document_detail_tax_id_document_detail_fkey",
                        column: x => x.id_document_detail,
                        principalTable: "document_detail",
                        principalColumn: "id_document_detail");
                    table.ForeignKey(
                        name: "document_detail_tax_id_type_tax_fkey",
                        column: x => x.id_type_tax,
                        principalTable: "type_tax",
                        principalColumn: "id_type_tax");
                });

            migrationBuilder.CreateIndex(
                name: "IX_document_charge_id_document",
                table: "document_charge",
                column: "id_document");

            migrationBuilder.CreateIndex(
                name: "IX_document_charge_id_type_detailed_charge",
                table: "document_charge",
                column: "id_type_detailed_charge");

            migrationBuilder.CreateIndex(
                name: "IX_document_detail_id_document",
                table: "document_detail",
                column: "id_document");

            migrationBuilder.CreateIndex(
                name: "IX_document_detail_Id_type_code_actual_price",
                table: "document_detail",
                column: "Id_type_code_actual_price");

            migrationBuilder.CreateIndex(
                name: "IX_document_detail_id_type_measure",
                table: "document_detail",
                column: "id_type_measure");

            migrationBuilder.CreateIndex(
                name: "IX_document_detail_id_type_product_code",
                table: "document_detail",
                column: "id_type_product_code");

            migrationBuilder.CreateIndex(
                name: "IX_document_detail_charge_id_document_detail",
                table: "document_detail_charge",
                column: "id_document_detail");

            migrationBuilder.CreateIndex(
                name: "IX_document_detail_charge_id_type_detailed_charge",
                table: "document_detail_charge",
                column: "id_type_detailed_charge");

            migrationBuilder.CreateIndex(
                name: "IX_document_detail_discount_id_document_detail",
                table: "document_detail_discount",
                column: "id_document_detail");

            migrationBuilder.CreateIndex(
                name: "IX_document_detail_discount_id_type_discount",
                table: "document_detail_discount",
                column: "id_type_discount");

            migrationBuilder.CreateIndex(
                name: "IX_document_detail_tax_id_document_detail",
                table: "document_detail_tax",
                column: "id_document_detail");

            migrationBuilder.CreateIndex(
                name: "IX_document_detail_tax_id_type_tax",
                table: "document_detail_tax",
                column: "id_type_tax");

            migrationBuilder.CreateIndex(
                name: "IX_document_discount_id_document",
                table: "document_discount",
                column: "id_document");

            migrationBuilder.CreateIndex(
                name: "IX_document_discount_id_type_discount",
                table: "document_discount",
                column: "id_type_discount");

            migrationBuilder.CreateIndex(
                name: "IX_document_payment_id_document",
                table: "document_payment",
                column: "id_document");

            migrationBuilder.CreateIndex(
                name: "IX_document_payment_id_type_form_payment",
                table: "document_payment",
                column: "id_type_form_payment");

            migrationBuilder.CreateIndex(
                name: "IX_document_payment_id_type_payment_methods",
                table: "document_payment",
                column: "id_type_payment_methods");

            migrationBuilder.CreateIndex(
                name: "IX_document_pdf_id_document",
                table: "document_pdf",
                column: "id_document");

            migrationBuilder.CreateIndex(
                name: "IX_document_response_dian_id_document",
                table: "document_response_dian",
                column: "id_document");

            migrationBuilder.CreateIndex(
                name: "IX_document_tax_id_document",
                table: "document_tax",
                column: "id_document");

            migrationBuilder.CreateIndex(
                name: "IX_document_tax_id_type_tax",
                table: "document_tax",
                column: "id_type_tax");

            migrationBuilder.CreateIndex(
                name: "IX_document_xml_id_document",
                table: "document_xml",
                column: "id_document");

            migrationBuilder.CreateIndex(
                name: "IX_documnet_id_type_document",
                table: "documnet",
                column: "id_type_document");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "document_charge");

            migrationBuilder.DropTable(
                name: "document_detail_charge");

            migrationBuilder.DropTable(
                name: "document_detail_discount");

            migrationBuilder.DropTable(
                name: "document_detail_tax");

            migrationBuilder.DropTable(
                name: "document_discount");

            migrationBuilder.DropTable(
                name: "document_payment");

            migrationBuilder.DropTable(
                name: "document_pdf");

            migrationBuilder.DropTable(
                name: "document_response_dian");

            migrationBuilder.DropTable(
                name: "document_tax");

            migrationBuilder.DropTable(
                name: "document_xml");

            migrationBuilder.DropTable(
                name: "document_detail");

            migrationBuilder.DropTable(
                name: "documnet");

            migrationBuilder.CreateTable(
                name: "invoice",
                columns: table => new
                {
                    id_invoice = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_type_document = table.Column<long>(type: "bigint", nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    cufe_cude = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    id_business = table.Column<long>(type: "bigint", nullable: true),
                    id_client = table.Column<long>(type: "bigint", nullable: true),
                    invoice_number = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    login = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    note = table.Column<string>(type: "text", nullable: true, defaultValueSql: "''::text"),
                    paid_amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    registration_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("invoice_pkey", x => x.id_invoice);
                    table.ForeignKey(
                        name: "invoice_id_type_document_fkey",
                        column: x => x.id_type_document,
                        principalTable: "type_document",
                        principalColumn: "id_type_document");
                });

            migrationBuilder.CreateTable(
                name: "charge_invoice",
                columns: table => new
                {
                    id_charge_invoice = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: true),
                    id_type_detailed_charge = table.Column<long>(type: "bigint", nullable: true),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    charge_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("charge_invoice_pkey", x => x.id_charge_invoice);
                    table.ForeignKey(
                        name: "charge_invoice_id_invoice_fkey",
                        column: x => x.id_invoice,
                        principalTable: "invoice",
                        principalColumn: "id_invoice");
                    table.ForeignKey(
                        name: "charge_invoice_id_type_detailed_charge_fkey",
                        column: x => x.id_type_detailed_charge,
                        principalTable: "type_detailed_charge",
                        principalColumn: "id_type_detailed_charge");
                });

            migrationBuilder.CreateTable(
                name: "electronic_receipt",
                columns: table => new
                {
                    id_electronic_receipt = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: true),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    pdf = table.Column<byte[]>(type: "bytea", nullable: true),
                    xml = table.Column<byte[]>(type: "bytea", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("electronic_receipt_pkey", x => x.id_electronic_receipt);
                    table.ForeignKey(
                        name: "electronic_receipt_id_invoice_fkey",
                        column: x => x.id_invoice,
                        principalTable: "invoice",
                        principalColumn: "id_invoice");
                });

            migrationBuilder.CreateTable(
                name: "invoice_detail",
                columns: table => new
                {
                    id_invoice_detail = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: true),
                    Id_type_code_actual_price = table.Column<long>(type: "bigint", nullable: true),
                    id_type_measure = table.Column<long>(type: "bigint", nullable: true),
                    id_type_product_code = table.Column<long>(type: "bigint", nullable: false),
                    actual_unit_price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    annotation = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    nit_mandante = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    product_brand = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, defaultValueSql: "'UNKNOW_BRAND'::character varying"),
                    product_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    product_description = table.Column<string>(type: "text", nullable: true),
                    product_model = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, defaultValueSql: "'UNKNOW_MODEL'::character varying"),
                    product_name = table.Column<string>(type: "text", nullable: true),
                    quantity = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    total_charges = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    total_discounts = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    total_price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    total_taxes = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    unit_price = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("invoice_detail_pkey", x => x.id_invoice_detail);
                    table.ForeignKey(
                        name: "invoice_detail_id_invoice_fkey",
                        column: x => x.id_invoice,
                        principalTable: "invoice",
                        principalColumn: "id_invoice");
                    table.ForeignKey(
                        name: "invoice_detail_id_type_code_actual_price_fkey",
                        column: x => x.Id_type_code_actual_price,
                        principalTable: "type_code_actual_price",
                        principalColumn: "id_type_code_actual_price");
                    table.ForeignKey(
                        name: "invoice_detail_id_type_measure_fkey",
                        column: x => x.id_type_measure,
                        principalTable: "type_measure",
                        principalColumn: "id_type_measure");
                    table.ForeignKey(
                        name: "invoice_detail_id_type_product_code_fkey",
                        column: x => x.id_type_product_code,
                        principalTable: "type_product_code",
                        principalColumn: "id_type_product_code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "invoice_discount",
                columns: table => new
                {
                    id_invoice_discount = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: true),
                    id_type_discount = table.Column<long>(type: "bigint", nullable: true),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    discount_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("invoice_discount_pkey", x => x.id_invoice_discount);
                    table.ForeignKey(
                        name: "invoice_discount_id_invoice_fkey",
                        column: x => x.id_invoice,
                        principalTable: "invoice",
                        principalColumn: "id_invoice");
                    table.ForeignKey(
                        name: "invoice_discount_id_type_discount_fkey",
                        column: x => x.id_type_discount,
                        principalTable: "type_discount",
                        principalColumn: "id_type_discount");
                });

            migrationBuilder.CreateTable(
                name: "invoice_pdf",
                columns: table => new
                {
                    id_invoice_pdf = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    pdf_bytes = table.Column<byte[]>(type: "bytea", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("invoice_pdf_pkey", x => x.id_invoice_pdf);
                    table.ForeignKey(
                        name: "invoice_pdf_id_invoice_fkey",
                        column: x => x.id_invoice,
                        principalTable: "invoice",
                        principalColumn: "id_invoice",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "invoice_xml",
                columns: table => new
                {
                    id_invoice_xml = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: false),
                    xml = table.Column<string>(type: "text", nullable: false),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("invoice_xml_pkey", x => x.id_invoice_xml);
                    table.ForeignKey(
                        name: "invoice_xml_id_invoice_fkey",
                        column: x => x.id_invoice,
                        principalTable: "invoice",
                        principalColumn: "id_invoice",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "payment_invoice",
                columns: table => new
                {
                    id_payment_invoice = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: true),
                    id_type_form_payment = table.Column<long>(type: "bigint", nullable: true),
                    id_type_payment_methods = table.Column<long>(type: "bigint", nullable: true),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    identifier = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    paid_amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("payment_invoice_pkey", x => x.id_payment_invoice);
                    table.ForeignKey(
                        name: "payment_invoice_id_invoice_fkey",
                        column: x => x.id_invoice,
                        principalTable: "invoice",
                        principalColumn: "id_invoice");
                    table.ForeignKey(
                        name: "payment_invoice_id_type_form_payment_fkey",
                        column: x => x.id_type_form_payment,
                        principalTable: "type_form_payment",
                        principalColumn: "id_type_form_payment");
                    table.ForeignKey(
                        name: "payment_invoice_id_type_payment_methods_fkey",
                        column: x => x.id_type_payment_methods,
                        principalTable: "type_payment_methods",
                        principalColumn: "id_type_payment_methods");
                });

            migrationBuilder.CreateTable(
                name: "response_dian_invoice",
                columns: table => new
                {
                    id_response_dian_invoice = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: false),
                    dian_response = table.Column<string>(type: "text", nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("response_dian_invoice_pkey", x => x.id_response_dian_invoice);
                    table.ForeignKey(
                        name: "response_dian_invoice_id_invoice_fkey",
                        column: x => x.id_invoice,
                        principalTable: "invoice",
                        principalColumn: "id_invoice",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tax_invoice",
                columns: table => new
                {
                    id_tax_invoice = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: true),
                    id_type_tax = table.Column<long>(type: "bigint", nullable: true),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    per_unit = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    tax_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("tax_invoice_pkey", x => x.id_tax_invoice);
                    table.ForeignKey(
                        name: "tax_invoice_id_invoice_fkey",
                        column: x => x.id_invoice,
                        principalTable: "invoice",
                        principalColumn: "id_invoice");
                    table.ForeignKey(
                        name: "tax_invoice_id_tax_invoice_fkey",
                        column: x => x.id_type_tax,
                        principalTable: "type_tax",
                        principalColumn: "id_type_tax");
                });

            migrationBuilder.CreateTable(
                name: "invoice_detail_charge",
                columns: table => new
                {
                    id_invoice_detail_charge = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice_detail = table.Column<long>(type: "bigint", nullable: true),
                    id_type_detailed_charge = table.Column<long>(type: "bigint", nullable: true),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    charge_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("invoice_detail_charge_pkey", x => x.id_invoice_detail_charge);
                    table.ForeignKey(
                        name: "invoice_detail_charge_id_invoice_detail_fkey",
                        column: x => x.id_invoice_detail,
                        principalTable: "invoice_detail",
                        principalColumn: "id_invoice_detail");
                    table.ForeignKey(
                        name: "invoice_detail_charge_id_type_detailed_charge_fkey",
                        column: x => x.id_type_detailed_charge,
                        principalTable: "type_detailed_charge",
                        principalColumn: "id_type_detailed_charge");
                });

            migrationBuilder.CreateTable(
                name: "invoice_detail_discount",
                columns: table => new
                {
                    id_invoice_detail_discount = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice_detail = table.Column<long>(type: "bigint", nullable: true),
                    id_type_discount = table.Column<long>(type: "bigint", nullable: true),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    discount_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("invoice_detail_discount_pkey", x => x.id_invoice_detail_discount);
                    table.ForeignKey(
                        name: "invoice_detail_discount_id_invoice_detail_fkey",
                        column: x => x.id_invoice_detail,
                        principalTable: "invoice_detail",
                        principalColumn: "id_invoice_detail");
                    table.ForeignKey(
                        name: "invoice_detail_discount_id_type_discount_fkey",
                        column: x => x.id_type_discount,
                        principalTable: "type_discount",
                        principalColumn: "id_type_discount");
                });

            migrationBuilder.CreateTable(
                name: "invoice_detail_tax",
                columns: table => new
                {
                    id_invoice_detail_tax = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice_detail = table.Column<long>(type: "bigint", nullable: true),
                    id_type_tax = table.Column<long>(type: "bigint", nullable: true),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    per_unit = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    tax_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("invoice_detail_tax_pkey", x => x.id_invoice_detail_tax);
                    table.ForeignKey(
                        name: "invoice_detail_tax_id_invoice_detail_fkey",
                        column: x => x.id_invoice_detail,
                        principalTable: "invoice_detail",
                        principalColumn: "id_invoice_detail");
                    table.ForeignKey(
                        name: "invoice_detail_tax_id_type_tax_fkey",
                        column: x => x.id_type_tax,
                        principalTable: "type_tax",
                        principalColumn: "id_type_tax");
                });

            migrationBuilder.CreateIndex(
                name: "IX_charge_invoice_id_invoice",
                table: "charge_invoice",
                column: "id_invoice");

            migrationBuilder.CreateIndex(
                name: "IX_charge_invoice_id_type_detailed_charge",
                table: "charge_invoice",
                column: "id_type_detailed_charge");

            migrationBuilder.CreateIndex(
                name: "IX_electronic_receipt_id_invoice",
                table: "electronic_receipt",
                column: "id_invoice");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_id_type_document",
                table: "invoice",
                column: "id_type_document");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_detail_id_invoice",
                table: "invoice_detail",
                column: "id_invoice");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_detail_Id_type_code_actual_price",
                table: "invoice_detail",
                column: "Id_type_code_actual_price");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_detail_id_type_measure",
                table: "invoice_detail",
                column: "id_type_measure");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_detail_id_type_product_code",
                table: "invoice_detail",
                column: "id_type_product_code");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_detail_charge_id_invoice_detail",
                table: "invoice_detail_charge",
                column: "id_invoice_detail");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_detail_charge_id_type_detailed_charge",
                table: "invoice_detail_charge",
                column: "id_type_detailed_charge");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_detail_discount_id_invoice_detail",
                table: "invoice_detail_discount",
                column: "id_invoice_detail");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_detail_discount_id_type_discount",
                table: "invoice_detail_discount",
                column: "id_type_discount");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_detail_tax_id_invoice_detail",
                table: "invoice_detail_tax",
                column: "id_invoice_detail");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_detail_tax_id_type_tax",
                table: "invoice_detail_tax",
                column: "id_type_tax");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_discount_id_invoice",
                table: "invoice_discount",
                column: "id_invoice");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_discount_id_type_discount",
                table: "invoice_discount",
                column: "id_type_discount");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_pdf_id_invoice",
                table: "invoice_pdf",
                column: "id_invoice");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_xml_id_invoice",
                table: "invoice_xml",
                column: "id_invoice");

            migrationBuilder.CreateIndex(
                name: "IX_payment_invoice_id_invoice",
                table: "payment_invoice",
                column: "id_invoice");

            migrationBuilder.CreateIndex(
                name: "IX_payment_invoice_id_type_form_payment",
                table: "payment_invoice",
                column: "id_type_form_payment");

            migrationBuilder.CreateIndex(
                name: "IX_payment_invoice_id_type_payment_methods",
                table: "payment_invoice",
                column: "id_type_payment_methods");

            migrationBuilder.CreateIndex(
                name: "IX_response_dian_invoice_id_invoice",
                table: "response_dian_invoice",
                column: "id_invoice");

            migrationBuilder.CreateIndex(
                name: "IX_tax_invoice_id_invoice",
                table: "tax_invoice",
                column: "id_invoice");

            migrationBuilder.CreateIndex(
                name: "IX_tax_invoice_id_type_tax",
                table: "tax_invoice",
                column: "id_type_tax");
        }
    }
}
