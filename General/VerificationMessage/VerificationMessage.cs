//Este codigo fue hecho en .net 6
using System.Net.Http;
using System.Text.Json;

namespace PruebaOnurix
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // El primer "id" de la respuesta del envio. No es el "id" que esta dentro de "data"
            VerificationMessage("AQUI_SU_CLIENT", "AQUI_SU_KEY", "AQUI_ID_DEL_ENVIO");
        }

        public static void VerificationMessage(string client, string key, string dispatchId)
        {
            using var httpClient = new HttpClient()
            {
                BaseAddress = new Uri("https://www.onurix.com/"),
            };
            // limit: mensajes por pagina, maximo 100
            string url = $"api/v1/messages-state?client={client}&key={key}&id={dispatchId}&limit=50";
            string? page = null;
            do
            {
                HttpResponseMessage request = httpClient.GetAsync(page == null ? url : $"{url}&page={page}").Result;
                string responseString = request.Content.ReadAsStringAsync().Result;
                Console.WriteLine(responseString);

                // Una pagina puede llegar vacia: solo next_page en null indica que no hay mas mensajes
                using var json = JsonDocument.Parse(responseString);
                page = json.RootElement.TryGetProperty("next_page", out var nextPage) ? nextPage.GetString() : null;
            } while (page != null);
        }
    }
}