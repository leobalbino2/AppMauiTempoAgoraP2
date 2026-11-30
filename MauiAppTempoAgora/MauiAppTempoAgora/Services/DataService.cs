using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;
using System.Net;

namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetTempo(string cidade)
        {
            Tempo? t = null;

            // string chave da api
            string chave = "6135072afe7f6cec1537d5cb08a5a1a2";

            // lang=pt_br para descrição vir em pt-br
            // EscapeDataString pra cidade com espaco ou acento funcionar (ex: São Paulo)
            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                         $"q={Uri.EscapeDataString(cidade)}&units=metric&lang=pt_br&appid={chave}";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage resp = await client.GetAsync(url);

                // se a api nao achar a cidade ela devolve 404
                if (resp.StatusCode == HttpStatusCode.NotFound)
                    throw new Exception("Cidade não encontrada");

                if (resp.IsSuccessStatusCode)
                {
                    string json = await resp.Content.ReadAsStringAsync();
                    // lê o conteúdo da string Json

                    JObject rascunho = JObject.Parse(json);
                    // armazena o conteúdo da string em Json

                    // o ?. evita erro se algum campo nao vier no Json
                    long? nascer = (long?)rascunho["sys"]?["sunrise"];
                    long? por = (long?)rascunho["sys"]?["sunset"];

                    t = new()
                    {
                        // nome da cidade que a propria API devolve
                        cidade = (string?)rascunho["name"],

                        // data e hora que a consulta foi feita, usada no historico
                        data_consulta = DateTime.Now,

                        lat = (double?)rascunho["coord"]?["lat"],
                        lon = (double?)rascunho["coord"]?["lon"],
                        description = (string?)rascunho["weather"]?[0]?["description"],
                        temp_max = (double?)rascunho["main"]?["temp_max"],
                        temp_min = (double?)rascunho["main"]?["temp_min"],
                        temp = (double?)rascunho["main"]?["temp"],
                        feels_like = (double?)rascunho["main"]?["feels_like"],
                        visibility = (int?)rascunho["visibility"],

                        // a API manda o horario em unix, entao converto pra data normal
                        sunrise = nascer.HasValue
                            ? DateTimeOffset.FromUnixTimeSeconds(nascer.Value).LocalDateTime
                            : null,
                        sunset = por.HasValue
                            ? DateTimeOffset.FromUnixTimeSeconds(por.Value).LocalDateTime
                            : null,

                        timezone = (int?)rascunho["timezone"],
                        icon = (string?)rascunho["weather"]?[0]?["icon"]
                    };
                }
            }//fecha using

            return t;
        }
    }
}
