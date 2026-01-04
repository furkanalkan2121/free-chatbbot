using System;
using System.Net.Http;
using System.Text;
using System.Text.Json; // .NET Core/5/6/8 içinde yerleşiktir
using System.Threading.Tasks;

public class GeminiService
{
    private readonly string _apiKey;
    private readonly string _endpoint;

    public GeminiService(string apiKey)
    {
        _apiKey = apiKey;
        // URL'nin sonundaki ":generateContent" kısmı çok önemli, o olmazsa 404 hatası verir.
        _endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={_apiKey}";
    }

    public async Task<string> CevapGetir(string kullaniciMesaji)
    {
        using (HttpClient client = new HttpClient())
        {
            // 1. Gönderilecek Veri Paketi (Gemini JSON Formatı)
            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = kullaniciMesaji }
                        }
                    }
                }
            };

            string jsonContent = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            // 2. İsteği Gönder
            HttpResponseMessage response = await client.PostAsync(_endpoint, content);

            if (response.IsSuccessStatusCode)
            {
                // 3. Cevabı Okuman ve Ayıkla
                string resultJson = await response.Content.ReadAsStringAsync();

                using (JsonDocument doc = JsonDocument.Parse(resultJson))
                {
                    // JSON ağacında cevabın olduğu yere iniyoruz: candidates[0] -> content -> parts[0] -> text
                    try
                    {
                        string botCevabi = doc.RootElement
                            .GetProperty("candidates")[0]
                            .GetProperty("content")
                            .GetProperty("parts")[0]
                            .GetProperty("text")
                            .GetString();

                        return botCevabi;
                    }
                    catch
                    {
                        return "Hata: Cevap ayıklanamadı.";
                    }
                }
            }
            else
            {
                return $"Hata Oluştu: {response.StatusCode}";
            }
        }
    }
}