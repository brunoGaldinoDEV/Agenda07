using Agenda07.Models;
using Newtonsoft.Json.Linq;
using System.Net;

namespace Agenda07.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade)
        {
            Tempo? t = null;

            string chave = "381e7d91f4e86b0eb61c4d87b87181c9";
            string url = $"https://api.openweathermap.org/data/2.5/weather?"
                           + $"q={cidade}&units=metric&appid={chave}";

            try { 
                using (HttpClient client = new HttpClient())
                {

                    HttpResponseMessage resp = await client.GetAsync(url);

                    if (resp.IsSuccessStatusCode)
                    {
                        string json = await resp.Content.ReadAsStringAsync();

                        var rascunho = JObject.Parse(json);

                        DateTime time = new();
                        DateTime sunrise = time.AddSeconds((double)rascunho["sys"]["sunrise"]).ToLocalTime();
                        DateTime sunset = time.AddSeconds((double)rascunho["sys"]["sunset"]).ToLocalTime();

                        t = new()
                        {
                            lat = (double)rascunho["coord"]["lat"],
                            lon = (double)rascunho["coord"]["lon"],
                            description = (string?)rascunho["weather"][0]["description"],
                            main = (string?)rascunho["weather"][0]["main"],
                            temp_max = (double?)rascunho["main"]["temp_min"],
                            temp_min = (double?)rascunho["main"]["temp_max"],
                            speed = (double?)rascunho["wind"]["speed"],
                            visibility = (int?)rascunho["visibility"],
                            sunrise = sunrise.ToString(),
                            sunset = sunset.ToString(),

                        };

                    }
                    else if (resp.StatusCode == HttpStatusCode.NotFound)
                    {
                        t = new()
                        {
                            description = "Cidade não encontrada. Verifique o nome e tente novamente."
                        };

                    }

                }
            }
            catch (HttpRequestException) {
                t = new()
                {
                    description = "Sem conexão com a internet."
                };
            }
            return t;
        }
    }
}
