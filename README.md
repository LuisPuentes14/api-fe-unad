

# api-fe-unad

**api-fe-unad** es una plataforma de facturación electrónica desarrollada con **.NET 9** y **C# 13**, diseñada para el mercado colombiano. Ofrece APIs robustas para la generación, gestión y validación de facturas de venta electrónicas, incluyendo la generación de PDFs y el cumplimiento con la **DIAN** (Dirección de Impuestos y Aduanas Nacionales).

## Características

* API RESTful para la gestión de facturas electrónicas.
* Generación de facturas en PDF con plantillas HTML personalizables.
* Integración con la DIAN para validación de facturas.
* Soporte para base de datos PostgreSQL mediante **Entity Framework Core**.
* Registro de logs con **NLog** (archivo y consola).
* Documentación interactiva de la API con **Swagger / OpenAPI**.
* Arquitectura modular con **Inversión de Control (IoC)** y proyectos por capas.
* **Soporte para Docker** para despliegues ágiles y consistentes.

## Estructura del Proyecto

* `Cie-co.Api`: Proyecto principal ASP.NET Core Web API.
* `Cie-co.Infraestructure`: Acceso a datos, persistencia e integración con servicios externos.
* `Cie-co.IoC`: Inyección de dependencias y registro de servicios.
* `Cie_co.Aplication`: Lógica de negocio y reglas de aplicación.

## Primeros Pasos

### Requisitos Previos

* [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
* [PostgreSQL](https://www.postgresql.org/) o [Docker Desktop](https://www.docker.com/products/docker-desktop/)
* Visual Studio 2022 o posterior

### Instalación Local

1. Clona el repositorio:
```bash
git clone https://github.com/LuisPuentes14/api-fe-unad.git
cd Cie-co

```


2. Configura la cadena de conexión en `appsettings.Development.json`.
3. Aplica las migraciones:
```bash
dotnet ef database update --project Cie-co.Infraestructure

```


4. Ejecuta la API:
```bash
dotnet run --project Cie-co.Api

```



---

## Despliegue con Docker

El proyecto incluye un `Dockerfile` optimizado con una estrategia de construcción en varias etapas (*Multi-stage build*).

### 1. Construir la imagen

Desde la **raíz del proyecto** (donde se encuentra la carpeta `Src`), ejecuta el siguiente comando:

```bash
docker build -t cie-co-api -f Src/Cie-co.Api/dockerfile .

```

### 2. Ejecutar el contenedor

Una vez construida la imagen, levanta el contenedor mapeando el puerto de tu preferencia (ejemplo 8089):

```bash
docker run -d \
  -p 8089:5400 \
  --name cie-co-container \
  -e ConnectionStrings__DefaultConnection="Host=tu_host_db;Database=CiecoDB;Username=postgres;Password=tu_pass" \
  cie-co-api

```

* **Acceso:** La API estará disponible en `http://localhost:8089/swagger`.
* **Nota:** Asegúrate de pasar las variables de entorno necesarias (como la conexión a la base de datos) usando el flag `-e`.

---

## Configuración del Entorno

| Variable | Descripción | Ejemplo |
| --- | --- | --- |
| `ASPNETCORE_ENVIRONMENT` | Entorno de ejecución | `Development` |
| `ConnectionStrings__DefaultConnection` | Cadena de conexión a PostgreSQL | `Host=localhost;Database=CiecoDB;Username=postgres;Password=admin` |
| `Dian__Endpoint` | URL base de la API de la DIAN | `https://api.dian.gov.co` |
| `Logging__FilePath` | Ruta del archivo de logs | `logs/app.log` |

## Tecnologías Utilizadas

* **.NET 9 / C# 13**
* **Entity Framework Core 9**
* **PostgreSQL**
* **Docker**
* **NLog**
* **Swagger / OpenAPI**

## Mejoras Futuras

* Soporte para **notas crédito y débito electrónicas**.
* Implementación de **carga masiva de facturas** vía CSV o Excel.
* Compatibilidad **multi-tenant** para múltiples empresas.
* Extensión de la integración DIAN con **seguimiento de documentos**.

