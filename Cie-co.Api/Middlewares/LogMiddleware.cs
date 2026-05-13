using Cie_co.Aplication.Log;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Cie_co.Api.Middlewares
{
    public class LogMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public LogMiddleware(
            RequestDelegate next,
            IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context, ILogAplication<LogMiddleware> logger)
        {
            // Lógica del middleware antes de pasar al siguiente en la cadena
            StringBuilder stringBuilder = new StringBuilder();
            StringBuilder headerBuilder = new StringBuilder();
            try
            {

                // Interceptando y leyendo la solicitud
                //------------------------------------------------------------------
                context.Request.EnableBuffering();
                var requestStream = new StreamReader(context.Request.Body);
                string requestBody = await requestStream.ReadToEndAsync();
                context.Request.Body.Position = 0;

                foreach (var header in context.Request.Headers)
                    headerBuilder.AppendLine($"  {header.Key}: {header.Value}");
                //------------------------------------------------------------------

                // Se alamacena informacion de la transaccion en trada
                //------------------------------------------------------------------
                stringBuilder.AppendLine("");
                stringBuilder.AppendLine("------------------------------------------------------------");
                stringBuilder.AppendLine("Request");
                stringBuilder.AppendLine("_______________________________________");
                stringBuilder.AppendLine($"Method: {context.Request.Method}");
                stringBuilder.AppendLine($"Headers: {headerBuilder.ToString()}");
                stringBuilder.AppendLine($"HttpContext: {context.Request.Path}");
                stringBuilder.AppendLine($"body:  {(requestBody == string.Empty ? requestBody : ModifyLog(requestBody))}");
                stringBuilder.AppendLine($"");
                //------------------------------------------------------------------               

                // Interceptando la respuesta
                //------------------------------------------------------------------
                var originalBodyStream = context.Response.Body;
                using var responseBodyStream = new MemoryStream();
                context.Response.Body = responseBodyStream;
                //------------------------------------------------------------------

                // Llamada al siguiente middleware en la cadena
                await _next(context);

                //se Obtiene el body de respuesta
                responseBodyStream.Seek(0, SeekOrigin.Begin);
                string responseBody = await new StreamReader(responseBodyStream).ReadToEndAsync();
                responseBodyStream.Seek(0, SeekOrigin.Begin);

                // Se alamacena informacion de la transaccion de salida
                //------------------------------------------------------------------
                stringBuilder.AppendLine($"Response");
                stringBuilder.AppendLine($"_______________________________________");
                stringBuilder.AppendLine($"status code: {context.Response.StatusCode}");
                stringBuilder.AppendLine(
                    $"body: {(responseBody == string.Empty ? responseBody : ModifyLog(responseBody))}");
                stringBuilder.AppendLine($"------------------------------------------------------------");
                //------------------------------------------------------------------


                // Registra la transaccion en el log
                logger.AddLineInformation(stringBuilder.ToString());
                Console.WriteLine(stringBuilder.ToString());

                // Copiando de nuevo el stream de respuesta al original
                await responseBodyStream.CopyToAsync(originalBodyStream);

            }
            catch (Exception e)
            {
                context.Response.StatusCode = 500; // Error server
                stringBuilder.AppendLine($"Error");
                stringBuilder.AppendLine($"_______________________________________");
                stringBuilder.AppendLine($"{e}");
                stringBuilder.AppendLine($"");
                stringBuilder.AppendLine($"Response");
                stringBuilder.AppendLine($"_______________________________________");
                stringBuilder.AppendLine($"status code: {context.Response.StatusCode}");
                stringBuilder.AppendLine($"------------------------------------------------------------");
                Console.WriteLine(stringBuilder.ToString());

                logger.AddLineError(stringBuilder.ToString());
                return;
            }

            logger.SaveLog();
        }

        private string ModifyLog(string json)
        {
            if (IsValidJson(json)) {
                var jsonNode = JsonNode.Parse(json);
                ReplaceBase64(jsonNode);
                return jsonNode.ToJsonString();
            }

            return json;
        }

        private void ReplaceBase64(JsonNode nodo)
        {
            if (nodo == null) return;

            List<string> listParameters =
                _configuration.GetSection("ReduceLogParameters:Parameters").Get<List<string>>();

            switch (nodo.GetValueKind())
            {
                case JsonValueKind.Object:
                    // Convertir explícitamente a JsonObject y usar propiedades correctamente
                    if (nodo is JsonObject jsonObject)
                    {
                        // Crear una lista de claves para evitar modificar la colección durante la iteración
                        var keys = jsonObject.Select(p => p.Key).ToList();

                        foreach (var key in keys)
                        {
                            // Verificar si la propiedad necesita ser modificada
                            if (listParameters.Any(x => StringComparer.OrdinalIgnoreCase.Equals(x, key)))
                            {
                                if (jsonObject[key] is JsonValue jsonValue)
                                {
                                    string value = jsonValue.ToString();
                                    string result = value.Length > 25
                                        ? value.Substring(0, 25)
                                        : value;

                                    // Reemplazar el valor directamente en el objeto
                                    jsonObject[key] = $"{result}...";
                                }
                            }

                            // Verificar y procesar nodos anidados
                            if (jsonObject[key] is JsonNode childNode)
                            {
                                ReplaceBase64(childNode);
                            }
                        }
                    }

                    break;

                case JsonValueKind.Array:
                    // Convertir explícitamente a JsonArray y procesar cada elemento
                    if (nodo is JsonArray jsonArray)
                    {
                        for (int i = 0; i < jsonArray.Count; i++)
                        {
                            if (jsonArray[i] is JsonNode element)
                            {
                                ReplaceBase64(element);
                            }
                        }
                    }

                    break;
            }
        }

        public bool IsValidJson(string texto)
        {
            try
            {
                JsonDocument.Parse(texto);
                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}
