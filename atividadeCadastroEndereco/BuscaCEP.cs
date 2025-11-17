using System;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace atividadeCadastroEndereco
{
    public class BuscaCEP
    {
        // Definição das propriedades que receberão os dados vindos do Json
        [JsonPropertyName("logradouro")]
        public string Rua { get; set; } = string.Empty;

        [JsonPropertyName("bairro")]
        public string Bairro { get; set; } = string.Empty;

        [JsonPropertyName("localidade")]
        public string Cidade { get; set; } = string.Empty;

        [JsonPropertyName("uf")]
        public string Estado { get; set; } = string.Empty;

        [JsonPropertyName("ddd")]
        public string Ddd { get; set; } = string.Empty;

        // Propriedade para verificar se algum erro de CEP foi encontrado
        [JsonPropertyName("erro")]
        public bool Erro { get; set; } = false;

        public BuscaCEP()
        {

        }

        // Método que utilizaremos para buscar o cep digitado elo usuário
        public static BuscaCEP Buscar(int cep)
        {
            try
            {
                using (var client = new WebClient())
                {
                    client.Encoding = System.Text.Encoding.UTF8;
                    string url = $"https://viacep.com.br/ws/{cep}/json/";
                    string jsonString = client.DownloadString(url);

                    // Dmétodo que vai deseserializar os dados
                    var resultado = JsonSerializer.Deserialize<BuscaCEP>(jsonString);

                    // em casos de erros ligados ao retorno
                    // testa se deserialização falhar ou o ViaCEP retornar erro, retorna null
                    if (resultado == null || resultado.Erro)
                    {
                        return null;
                    }

                    return resultado;
                }
            }
            catch (Exception)
            {
                // em casos de erros que não estejam ligados ao cep: erros de conexão, de rede, etc...
                return null;
            }
        }
    }
}
