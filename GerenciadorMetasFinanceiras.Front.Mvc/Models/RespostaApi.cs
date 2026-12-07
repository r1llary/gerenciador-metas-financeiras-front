using System.Text.Json.Serialization;

namespace GerenciadorMetasFinanceiras.Front.Mvc.Models
{
    public class RespostaApi<T>
    {
        [JsonPropertyName("message")]
        public string Mensagem { get; set; } = string.Empty;

        public T? Dados { get; set; }
    }
}
