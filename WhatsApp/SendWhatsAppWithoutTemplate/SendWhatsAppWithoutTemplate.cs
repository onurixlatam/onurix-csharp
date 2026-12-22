//Este codigo fue hecho en .net 6
using System.Text;
using System.Net.Http;

namespace PruebaOnurix
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WhatsAppSendWithoutTemplate();
        }

        public static void WhatsAppSendWithoutTemplate()
        {
            string key = "AQUI_SU_SECRET_KEY";
            string client = "AQUI_SU_CLIENT_ID";
            string phoneSenderId = "AQUI_EL_ID_DEL_NUMERO_DE_TELEFONO_REMITENTE";
            string jsonBody = @"{
                ""phone"": ""AQUI_EL_TELEFONO_DESTINO"",
                ""message"": {
                    ""type"" : ""text"",
                    ""value"": ""AQUI_EL_MENSAJE""
                }
            }";

            // Para enviar un archivo, quite los comentarios de este bloque. Tipos: "image", "document", "video" o "audio".
            // - link: o "meta_media_id" con el ID de un archivo ya subido a Meta, nunca ambos
            // - filename: solo para "document", donde es obligatorio
            // - caption: opcional, hasta 1024 caracteres. No aplica a "audio"
            // jsonBody = @"{
            //     ""phone"": ""AQUI_EL_TELEFONO_DESTINO"",
            //     ""message"": {
            //         ""type"": ""document"",
            //         ""value"": {
            //             ""link"": ""AQUI_URL_HTTPS_PUBLICA_DEL_ARCHIVO"",
            //             ""filename"": ""AQUI_NOMBRE_DEL_ARCHIVO.pdf"",
            //             ""caption"": ""AQUI_TEXTO_QUE_ACOMPANA_AL_ARCHIVO""
            //         }
            //     }
            // }";

            using var httpClient = new HttpClient()
            {
                BaseAddress = new Uri("https://www.onurix.com/"),
            };
            
            HttpResponseMessage request = httpClient.PostAsync($"api/v1/whatsapp/send/no-template?client={client}&key={key}&phone-sender-id={phoneSenderId}", new StringContent(jsonBody, Encoding.UTF8, "application/json")).Result;
            string responseString = request.Content.ReadAsStringAsync().Result;
            Console.WriteLine(responseString);
        }
    }
}