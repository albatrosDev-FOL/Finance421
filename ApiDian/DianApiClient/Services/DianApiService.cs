using System;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using DianApiClient.Models;
using Newtonsoft.Json;


namespace DianApiClient.Services
{
    /// <summary>
    /// Servicio para consumir la API REST de DIAN para obtener datos del adquirente
    /// Basado en la Resolución 000202 de 2025 – Resolución 000165 de 2023
    /// </summary>
    public class DianApiService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;
        private bool _disposed = false;

        public DianApiService()
        {
            _httpClient = new HttpClient();
            //_apiUrl = "https://w6ae151i05.execute-api.us-east-1.amazonaws.com/Prod/emision/getAdquiriente";

            _apiUrl = ConfigurationManager.AppSettings["DianApiUrl"];

            // Configurar headers por defecto
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "DianApiClient/1.0");

            // Timeout de 30 segundos
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        /// <summary>
        /// Obtiene los datos del adquirente consultando la API de DIAN
        /// </summary>
        /// <param name="tipoIdentificacion">Tipo de documento de identificación</param>
        /// <param name="identificacion">Número de identificación</param>
        /// <returns>Respuesta con los datos del adquirente</returns>
        public AdquirenteResponse ObtenerDatosAdquirenteS(string tipoIdentificacion, string identificacion)
        {
            try
            {
                // Validar parámetros de entrada
                if (string.IsNullOrWhiteSpace(tipoIdentificacion))
                    throw new ArgumentException("El tipo de identificación es requerido", nameof(tipoIdentificacion));

                if (string.IsNullOrWhiteSpace(identificacion))
                    throw new ArgumentException("La identificación es requerida", nameof(identificacion));

                // Crear el objeto de solicitud
                var request = new AdquirenteRequest
                {
                    TipoIdentificacion = tipoIdentificacion,
                    Identificacion = identificacion
                };

                // Serializar la solicitud
                var jsonRequest = JsonConvert.SerializeObject(request, Formatting.Indented);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                // Realizar la solicitud POST
                //System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                var response =  _httpClient.PostAsync(_apiUrl, content).Result;

                // Leer la respuesta
                var jsonResponse =  response.Content.ReadAsStringAsync().Result;

                // Si la respuesta HTTP es exitosa, deserializar
                if (response.IsSuccessStatusCode)
                {
                    AdquirenteResponse adquirenteResponse = JsonConvert.DeserializeObject<AdquirenteResponse>(jsonResponse);
                    return adquirenteResponse;                  
                }
                else
                {
                    // Manejar errores HTTP
                    throw new HttpRequestException($"Error en la solicitud: {response.StatusCode} - {response.ReasonPhrase}. Respuesta: {jsonResponse}");
                }
            }
            catch (TaskCanceledException ex)
            {
                throw new TimeoutException("La solicitud a la API de DIAN ha excedido el tiempo límite", ex);
            }
            catch (HttpRequestException)
            {
                throw; // Re-lanzar errores HTTP
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException("Error al procesar la respuesta JSON de la API", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error inesperado al consultar la API de DIAN: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Versión síncrona del método para compatibilidad con .NET Framework 4.8
        /// </summary>
        /// <param name="tipoIdentificacion">Tipo de documento de identificación</param>
        /// <param name="identificacion">Número de identificación</param>
        /// <returns>Respuesta con los datos del adquirente</returns>
        public AdquirenteResponse ObtenerDatosAdquirente(string tipoIdentificacion, string identificacion)
        {
            try
            {
                return ObtenerDatosAdquirenteS(tipoIdentificacion, identificacion);
            }
            catch (AggregateException ex)
            {
                // Desempaquetar la excepción interna para mejor manejo de errores
                throw ex.InnerException ?? ex;
            }
        }

        /// <summary>
        /// Valida si un tipo de identificación es válido
        /// </summary>
        /// <param name="tipoIdentificacion">Tipo de identificación a validar</param>
        /// <returns>True si es válido</returns>
        public bool ValidarTipoIdentificacion(string tipoIdentificacion)
        {
            var tiposValidos = new[]
            {
                TiposIdentificacion.NIT,
                TiposIdentificacion.CEDULA_CIUDADANIA,
                TiposIdentificacion.CEDULA_EXTRANJERIA,
                TiposIdentificacion.TARJETA_IDENTIDAD,
                TiposIdentificacion.PASAPORTE,
                TiposIdentificacion.REGISTRO_CIVIL,
                TiposIdentificacion.DOCUMENTO_EXTRANJERO
            };

            return Array.Exists(tiposValidos, tipo => tipo == tipoIdentificacion);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                _httpClient?.Dispose();
                _disposed = true;
            }
        }
    }
}