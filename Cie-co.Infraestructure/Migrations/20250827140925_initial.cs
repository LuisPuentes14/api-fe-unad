using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Cie_co.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "city",
                columns: table => new
                {
                    id_city = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    id_state = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("city_pkey", x => x.id_city);
                });

            migrationBuilder.CreateTable(
                name: "country",
                columns: table => new
                {
                    id_country = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("country_pkey", x => x.id_country);
                });

            migrationBuilder.CreateTable(
                name: "permission",
                columns: table => new
                {
                    id_permission = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    update_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    update_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("permission_pkey", x => x.id_permission);
                });

            migrationBuilder.CreateTable(
                name: "role",
                columns: table => new
                {
                    id_role = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_business = table.Column<long>(type: "bigint", nullable: true),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("role_pkey", x => x.id_role);
                });

            migrationBuilder.CreateTable(
                name: "state",
                columns: table => new
                {
                    id_state = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    id_country = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("state_pkey", x => x.id_state);
                });

            migrationBuilder.CreateTable(
                name: "tax_invoice",
                columns: table => new
                {
                    id_tax_invoice = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: true),
                    id_type_tax = table.Column<long>(type: "bigint", nullable: true),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    tax_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("tax_invoice_pkey", x => x.id_tax_invoice);
                });

            migrationBuilder.CreateTable(
                name: "type_contributor",
                columns: table => new
                {
                    id_type_contributor = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_contributor_pkey", x => x.id_type_contributor);
                });

            migrationBuilder.CreateTable(
                name: "type_detailed_charge",
                columns: table => new
                {
                    id_type_detailed_charge = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_detailed_charge_pkey", x => x.id_type_detailed_charge);
                });

            migrationBuilder.CreateTable(
                name: "type_discount",
                columns: table => new
                {
                    id_type_discount = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_discount_pkey", x => x.id_type_discount);
                });

            migrationBuilder.CreateTable(
                name: "type_document",
                columns: table => new
                {
                    id_type_document = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_document_pkey", x => x.id_type_document);
                });

            migrationBuilder.CreateTable(
                name: "type_fiscal_responsibility",
                columns: table => new
                {
                    id_type_fiscal_responsibility = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_fiscal_responsibility_pkey", x => x.id_type_fiscal_responsibility);
                });

            migrationBuilder.CreateTable(
                name: "type_form_payment",
                columns: table => new
                {
                    id_type_form_payment = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_form_payment_pkey", x => x.id_type_form_payment);
                });

            migrationBuilder.CreateTable(
                name: "type_identification",
                columns: table => new
                {
                    id_type_identification = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_identification_pkey", x => x.id_type_identification);
                });

            migrationBuilder.CreateTable(
                name: "type_measure",
                columns: table => new
                {
                    id_type_measure = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_measure_pkey", x => x.id_type_measure);
                });

            migrationBuilder.CreateTable(
                name: "type_of_environment",
                columns: table => new
                {
                    id_type_environment = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_of_environment_pkey", x => x.id_type_environment);
                });

            migrationBuilder.CreateTable(
                name: "type_payment_methods",
                columns: table => new
                {
                    id_type_payment_methods = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_payment_methods_pkey", x => x.id_type_payment_methods);
                });

            migrationBuilder.CreateTable(
                name: "type_tax",
                columns: table => new
                {
                    id_type_tax = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_tax_pkey", x => x.id_type_tax);
                });

            migrationBuilder.CreateTable(
                name: "type_tax_regime",
                columns: table => new
                {
                    id_type_tax_regime = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("type_tax_regime_pkey", x => x.id_type_tax_regime);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id_user = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_business = table.Column<long>(type: "bigint", nullable: true),
                    full_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    email = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    login = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    password = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    reset_password = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    active = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    attempts = table.Column<int>(type: "integer", nullable: true, defaultValue: 0),
                    password_expiration_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "(CURRENT_TIMESTAMP + '3 mons'::interval)"),
                    double_factor_enabled = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    double_factor_code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    update_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    update_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("users_pkey", x => x.id_user);
                    table.UniqueConstraint("AK_users_login", x => x.login);
                });

            migrationBuilder.CreateTable(
                name: "web_module",
                columns: table => new
                {
                    id_web_module = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_web_module_father = table.Column<long>(type: "bigint", nullable: true),
                    title = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    url = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    icon = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    index = table.Column<int>(type: "integer", nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    update_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    update_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("web_module_pkey", x => x.id_web_module);
                });

            migrationBuilder.CreateTable(
                name: "invoice",
                columns: table => new
                {
                    id_invoice = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_business = table.Column<long>(type: "bigint", nullable: true),
                    invoice_number = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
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
                    table.PrimaryKey("invoice_pkey", x => x.id_invoice);
                    table.ForeignKey(
                        name: "invoice_id_type_document_fkey",
                        column: x => x.id_type_document,
                        principalTable: "type_document",
                        principalColumn: "id_type_document");
                });

            migrationBuilder.CreateTable(
                name: "business",
                columns: table => new
                {
                    id_business = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    business_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    tax_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    address = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    phone = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    email = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    currency_symbol = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    logo_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    logo_url = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    commercial_registration = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, defaultValueSql: "'00000-00'::character varying"),
                    id_country = table.Column<long>(type: "bigint", nullable: true),
                    id_state = table.Column<long>(type: "bigint", nullable: true),
                    id_city = table.Column<long>(type: "bigint", nullable: true),
                    id_type_identification = table.Column<long>(type: "bigint", nullable: true),
                    id_type_contributor = table.Column<long>(type: "bigint", nullable: true),
                    id_type_tax_regime = table.Column<long>(type: "bigint", nullable: true),
                    id_type_fiscal_responsibility = table.Column<long>(type: "bigint", nullable: true),
                    identification_software = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    pin_software = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    id_type_environment = table.Column<long>(type: "bigint", nullable: true),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    update_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    update_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("business_pkey", x => x.id_business);
                    table.ForeignKey(
                        name: "business_id_city_fkey",
                        column: x => x.id_city,
                        principalTable: "city",
                        principalColumn: "id_city");
                    table.ForeignKey(
                        name: "business_id_country_fkey",
                        column: x => x.id_country,
                        principalTable: "country",
                        principalColumn: "id_country");
                    table.ForeignKey(
                        name: "business_id_state_fkey",
                        column: x => x.id_state,
                        principalTable: "state",
                        principalColumn: "id_state");
                    table.ForeignKey(
                        name: "business_id_type_contributor_fkey",
                        column: x => x.id_type_contributor,
                        principalTable: "type_contributor",
                        principalColumn: "id_type_contributor");
                    table.ForeignKey(
                        name: "business_id_type_environment_fkey",
                        column: x => x.id_type_environment,
                        principalTable: "type_of_environment",
                        principalColumn: "id_type_environment");
                    table.ForeignKey(
                        name: "business_id_type_fiscal_responsibility_fkey",
                        column: x => x.id_type_fiscal_responsibility,
                        principalTable: "type_fiscal_responsibility",
                        principalColumn: "id_type_fiscal_responsibility");
                    table.ForeignKey(
                        name: "business_id_type_identification_fkey",
                        column: x => x.id_type_identification,
                        principalTable: "type_identification",
                        principalColumn: "id_type_identification");
                    table.ForeignKey(
                        name: "business_id_type_tax_regime_fkey",
                        column: x => x.id_type_tax_regime,
                        principalTable: "type_tax_regime",
                        principalColumn: "id_type_tax_regime");
                });

            migrationBuilder.CreateTable(
                name: "role_user",
                columns: table => new
                {
                    id_role_user = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    login = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    id_role = table.Column<long>(type: "bigint", nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    update_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    update_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("role_user_pkey", x => x.id_role_user);
                    table.ForeignKey(
                        name: "role_user_id_role_fkey",
                        column: x => x.id_role,
                        principalTable: "role",
                        principalColumn: "id_role");
                    table.ForeignKey(
                        name: "role_user_login_fkey",
                        column: x => x.login,
                        principalTable: "users",
                        principalColumn: "login");
                });

            migrationBuilder.CreateTable(
                name: "role_permission",
                columns: table => new
                {
                    id_role_permission = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_role = table.Column<long>(type: "bigint", nullable: false),
                    id_permission = table.Column<long>(type: "bigint", nullable: false),
                    id_web_module = table.Column<long>(type: "bigint", nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    update_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    update_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("role_permission_pkey", x => x.id_role_permission);
                    table.ForeignKey(
                        name: "role_permission_id_permission_fkey",
                        column: x => x.id_permission,
                        principalTable: "permission",
                        principalColumn: "id_permission");
                    table.ForeignKey(
                        name: "role_permission_id_role_fkey",
                        column: x => x.id_role,
                        principalTable: "role",
                        principalColumn: "id_role");
                    table.ForeignKey(
                        name: "role_permission_id_web_module_fkey",
                        column: x => x.id_web_module,
                        principalTable: "web_module",
                        principalColumn: "id_web_module");
                });

            migrationBuilder.CreateTable(
                name: "charge_invoice",
                columns: table => new
                {
                    id_charge_invoice = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: true),
                    id_type_detailed_charge = table.Column<long>(type: "bigint", nullable: true),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    charge_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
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
                    xml = table.Column<byte[]>(type: "bytea", nullable: true),
                    pdf = table.Column<byte[]>(type: "bytea", nullable: true),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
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
                    product_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    product_name = table.Column<string>(type: "text", nullable: true),
                    product_description = table.Column<string>(type: "text", nullable: true),
                    product_brand = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, defaultValueSql: "'UNKNOW_BRAND'::character varying"),
                    product_model = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, defaultValueSql: "'UNKNOW_MODEL'::character varying"),
                    id_type_measure = table.Column<long>(type: "bigint", nullable: true),
                    unit_price = table.Column<long>(type: "bigint", nullable: true),
                    quantity = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    total_price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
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
                        name: "invoice_detail_id_type_measure_fkey",
                        column: x => x.id_type_measure,
                        principalTable: "type_measure",
                        principalColumn: "id_type_measure");
                });

            migrationBuilder.CreateTable(
                name: "invoice_discount",
                columns: table => new
                {
                    id_invoice_discount = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: true),
                    id_type_discount = table.Column<long>(type: "bigint", nullable: true),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    discount_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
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
                name: "payment_invoice",
                columns: table => new
                {
                    id_payment_invoice = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice = table.Column<long>(type: "bigint", nullable: true),
                    id_type_form_payment = table.Column<long>(type: "bigint", nullable: true),
                    id_type_payment_methods = table.Column<long>(type: "bigint", nullable: true),
                    paid_amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true, defaultValueSql: "0"),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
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
                name: "certificate",
                columns: table => new
                {
                    id_certificate = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_business = table.Column<long>(type: "bigint", nullable: true),
                    certificate = table.Column<byte[]>(type: "bytea", nullable: true),
                    password = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    start_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    end_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    update_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    update_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("certificate_pkey", x => x.id_certificate);
                    table.ForeignKey(
                        name: "certificate_id_business_fkey",
                        column: x => x.id_business,
                        principalTable: "business",
                        principalColumn: "id_business");
                });

            migrationBuilder.CreateTable(
                name: "customer",
                columns: table => new
                {
                    id_customer = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_business = table.Column<long>(type: "bigint", nullable: true),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    dni = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    address = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    commercial_registration = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, defaultValueSql: "'00000-00'::character varying"),
                    id_country = table.Column<long>(type: "bigint", nullable: true),
                    id_state = table.Column<long>(type: "bigint", nullable: true),
                    id_city = table.Column<long>(type: "bigint", nullable: true),
                    id_type_identification = table.Column<long>(type: "bigint", nullable: true),
                    id_type_contributor = table.Column<long>(type: "bigint", nullable: true),
                    id_type_tax_regime = table.Column<long>(type: "bigint", nullable: true),
                    id_type_fiscal_responsibility = table.Column<long>(type: "bigint", nullable: true),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    update_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    update_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("customer_pkey", x => x.id_customer);
                    table.ForeignKey(
                        name: "customer_id_business_fkey",
                        column: x => x.id_business,
                        principalTable: "business",
                        principalColumn: "id_business");
                    table.ForeignKey(
                        name: "customer_id_city_fkey",
                        column: x => x.id_city,
                        principalTable: "city",
                        principalColumn: "id_city");
                    table.ForeignKey(
                        name: "customer_id_country_fkey",
                        column: x => x.id_country,
                        principalTable: "country",
                        principalColumn: "id_country");
                    table.ForeignKey(
                        name: "customer_id_state_fkey",
                        column: x => x.id_state,
                        principalTable: "state",
                        principalColumn: "id_state");
                    table.ForeignKey(
                        name: "customer_id_type_contributor_fkey",
                        column: x => x.id_type_contributor,
                        principalTable: "type_contributor",
                        principalColumn: "id_type_contributor");
                    table.ForeignKey(
                        name: "customer_id_type_fiscal_responsibility_fkey",
                        column: x => x.id_type_fiscal_responsibility,
                        principalTable: "type_fiscal_responsibility",
                        principalColumn: "id_type_fiscal_responsibility");
                    table.ForeignKey(
                        name: "customer_id_type_identification_fkey",
                        column: x => x.id_type_identification,
                        principalTable: "type_identification",
                        principalColumn: "id_type_identification");
                    table.ForeignKey(
                        name: "customer_id_type_tax_regime_fkey",
                        column: x => x.id_type_tax_regime,
                        principalTable: "type_tax_regime",
                        principalColumn: "id_type_tax_regime");
                });

            migrationBuilder.CreateTable(
                name: "number_range",
                columns: table => new
                {
                    id_number_range = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_business = table.Column<long>(type: "bigint", nullable: false),
                    technical_key = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    resolution_number = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    resolution_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    start_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    end_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    prefix = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    start_number = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L),
                    end_number = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L),
                    current_number = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L),
                    id_type_document = table.Column<long>(type: "bigint", nullable: false),
                    register_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    updated_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("number_range_pkey", x => x.id_number_range);
                    table.ForeignKey(
                        name: "number_range_id_business_fkey",
                        column: x => x.id_business,
                        principalTable: "business",
                        principalColumn: "id_business");
                    table.ForeignKey(
                        name: "number_range_id_type_document_fkey",
                        column: x => x.id_type_document,
                        principalTable: "type_document",
                        principalColumn: "id_type_document");
                });

            migrationBuilder.CreateTable(
                name: "invoice_detail_charge",
                columns: table => new
                {
                    id_invoice_detail_charge = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice_detail = table.Column<long>(type: "bigint", nullable: true),
                    id_type_detailed_charge = table.Column<long>(type: "bigint", nullable: true),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    charge_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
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
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    discount_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("invoice_detail_discount_pkey", x => x.id_invoice_detail_discount);
                    table.ForeignKey(
                        name: "invoice_detail_discount_id_invoice_detail_fkey",
                        column: x => x.id_invoice_detail,
                        principalTable: "invoice_detail",
                        principalColumn: "id_invoice_detail");
                });

            migrationBuilder.CreateTable(
                name: "invoice_detail_tax",
                columns: table => new
                {
                    id_invoice_detail_tax = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_invoice_detail = table.Column<long>(type: "bigint", nullable: true),
                    id_type_tax = table.Column<long>(type: "bigint", nullable: true),
                    percentage = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    tax_base = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    create_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    create_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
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
                name: "IX_business_id_city",
                table: "business",
                column: "id_city");

            migrationBuilder.CreateIndex(
                name: "IX_business_id_country",
                table: "business",
                column: "id_country");

            migrationBuilder.CreateIndex(
                name: "IX_business_id_state",
                table: "business",
                column: "id_state");

            migrationBuilder.CreateIndex(
                name: "IX_business_id_type_contributor",
                table: "business",
                column: "id_type_contributor");

            migrationBuilder.CreateIndex(
                name: "IX_business_id_type_environment",
                table: "business",
                column: "id_type_environment");

            migrationBuilder.CreateIndex(
                name: "IX_business_id_type_fiscal_responsibility",
                table: "business",
                column: "id_type_fiscal_responsibility");

            migrationBuilder.CreateIndex(
                name: "IX_business_id_type_identification",
                table: "business",
                column: "id_type_identification");

            migrationBuilder.CreateIndex(
                name: "IX_business_id_type_tax_regime",
                table: "business",
                column: "id_type_tax_regime");

            migrationBuilder.CreateIndex(
                name: "IX_certificate_id_business",
                table: "certificate",
                column: "id_business");

            migrationBuilder.CreateIndex(
                name: "IX_charge_invoice_id_invoice",
                table: "charge_invoice",
                column: "id_invoice");

            migrationBuilder.CreateIndex(
                name: "IX_charge_invoice_id_type_detailed_charge",
                table: "charge_invoice",
                column: "id_type_detailed_charge");

            migrationBuilder.CreateIndex(
                name: "city_code_name_key",
                table: "city",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "country_code_name_key",
                table: "country",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_customer_id_business",
                table: "customer",
                column: "id_business");

            migrationBuilder.CreateIndex(
                name: "IX_customer_id_city",
                table: "customer",
                column: "id_city");

            migrationBuilder.CreateIndex(
                name: "IX_customer_id_country",
                table: "customer",
                column: "id_country");

            migrationBuilder.CreateIndex(
                name: "IX_customer_id_state",
                table: "customer",
                column: "id_state");

            migrationBuilder.CreateIndex(
                name: "IX_customer_id_type_contributor",
                table: "customer",
                column: "id_type_contributor");

            migrationBuilder.CreateIndex(
                name: "IX_customer_id_type_fiscal_responsibility",
                table: "customer",
                column: "id_type_fiscal_responsibility");

            migrationBuilder.CreateIndex(
                name: "IX_customer_id_type_identification",
                table: "customer",
                column: "id_type_identification");

            migrationBuilder.CreateIndex(
                name: "IX_customer_id_type_tax_regime",
                table: "customer",
                column: "id_type_tax_regime");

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
                name: "IX_invoice_detail_id_type_measure",
                table: "invoice_detail",
                column: "id_type_measure");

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
                name: "IX_number_range_id_business",
                table: "number_range",
                column: "id_business");

            migrationBuilder.CreateIndex(
                name: "IX_number_range_id_type_document",
                table: "number_range",
                column: "id_type_document");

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
                name: "permission_name_key",
                table: "permission",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_role_permission_id_permission",
                table: "role_permission",
                column: "id_permission");

            migrationBuilder.CreateIndex(
                name: "IX_role_permission_id_web_module",
                table: "role_permission",
                column: "id_web_module");

            migrationBuilder.CreateIndex(
                name: "role_permission_id_role_id_permission_id_web_module_key",
                table: "role_permission",
                columns: new[] { "id_role", "id_permission", "id_web_module" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_role_user_id_role",
                table: "role_user",
                column: "id_role");

            migrationBuilder.CreateIndex(
                name: "role_user_login_id_role_key",
                table: "role_user",
                columns: new[] { "login", "id_role" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "state_code_name_key",
                table: "state",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "type_contributor_code_name_key",
                table: "type_contributor",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "type_detailed_charge_code_name_key",
                table: "type_detailed_charge",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "type_discount_code_name_key",
                table: "type_discount",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "type_document_name_key",
                table: "type_document",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "type_fiscal_responsibility_code_name_key",
                table: "type_fiscal_responsibility",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "type_form_payment_code_name_key",
                table: "type_form_payment",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "type_identification_code_name_key",
                table: "type_identification",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "type_measure_code_name_key",
                table: "type_measure",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "type_of_environment_code_name_key",
                table: "type_of_environment",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "type_payment_methods_code_name_key",
                table: "type_payment_methods",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "type_tax_code_name_key",
                table: "type_tax",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "type_tax_regime_code_name_key",
                table: "type_tax_regime",
                columns: new[] { "code", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "users_login_key",
                table: "users",
                column: "login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "certificate");

            migrationBuilder.DropTable(
                name: "charge_invoice");

            migrationBuilder.DropTable(
                name: "customer");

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
                name: "number_range");

            migrationBuilder.DropTable(
                name: "payment_invoice");

            migrationBuilder.DropTable(
                name: "role_permission");

            migrationBuilder.DropTable(
                name: "role_user");

            migrationBuilder.DropTable(
                name: "tax_invoice");

            migrationBuilder.DropTable(
                name: "type_detailed_charge");

            migrationBuilder.DropTable(
                name: "invoice_detail");

            migrationBuilder.DropTable(
                name: "type_tax");

            migrationBuilder.DropTable(
                name: "type_discount");

            migrationBuilder.DropTable(
                name: "business");

            migrationBuilder.DropTable(
                name: "type_form_payment");

            migrationBuilder.DropTable(
                name: "type_payment_methods");

            migrationBuilder.DropTable(
                name: "permission");

            migrationBuilder.DropTable(
                name: "web_module");

            migrationBuilder.DropTable(
                name: "role");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "invoice");

            migrationBuilder.DropTable(
                name: "type_measure");

            migrationBuilder.DropTable(
                name: "city");

            migrationBuilder.DropTable(
                name: "country");

            migrationBuilder.DropTable(
                name: "state");

            migrationBuilder.DropTable(
                name: "type_contributor");

            migrationBuilder.DropTable(
                name: "type_of_environment");

            migrationBuilder.DropTable(
                name: "type_fiscal_responsibility");

            migrationBuilder.DropTable(
                name: "type_identification");

            migrationBuilder.DropTable(
                name: "type_tax_regime");

            migrationBuilder.DropTable(
                name: "type_document");
        }
    }
}
