using System.Collections.Generic;
using Newtonsoft.Json;

namespace DianApiClient.Models
{
    /// <summary>
    /// Modelo para la solicitud de datos del adquirente
    /// </summary>
    public class AdquirenteRequest
    {
        [JsonProperty("TipoIdentificacion")]
        public string TipoIdentificacion { get; set; }

        [JsonProperty("Identificacion")]
        public string Identificacion { get; set; }
    }

    /// <summary>
    /// Modelo para la respuesta de datos del adquirente
    /// </summary>
    public class AdquirenteResponse
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("razonSocial")]
        public string RazonSocial { get; set; }

        [JsonProperty("trackId")]
        public string TrackId { get; set; }

        [JsonProperty("nit")]
        public string Nit { get; set; }

        [JsonProperty("succeeded")]
        public bool Succeeded { get; set; }

        [JsonProperty("reasonCode")]
        public ReasonCode ReasonCode { get; set; }

        [JsonProperty("messages")]
        public List<string> Messages { get; set; }
    }

    /// <summary>
    /// Modelo para el código de razón en la respuesta
    /// </summary>
    public class ReasonCode
    {
        [JsonProperty("value")]
        public int Value { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    /// <summary>
    /// Tipos de identificación disponibles
    /// </summary>
    public static class TiposIdentificacion
    {
        public const string NIT = "31";
        public const string CEDULA_CIUDADANIA = "13";
        public const string CEDULA_EXTRANJERIA = "22";
        public const string TARJETA_IDENTIDAD = "12";
        public const string PASAPORTE = "41";
        public const string REGISTRO_CIVIL = "11";
        public const string DOCUMENTO_EXTRANJERO = "42";
    }
}