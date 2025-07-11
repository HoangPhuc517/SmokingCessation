using SmokingCessation.Domain.Interfaces.AIGeneric;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Infrastructure.Services
{
    public class GenerateMotivationService : IGenerateMotivationService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GenerateMotivationService(
            IHttpClientFactory httpClientFactory,
            IOptions<OpenAiOptions> openAiOptions)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.Timeout = TimeSpan.FromMinutes(3);
            _apiKey = openAiOptions.Value.ApiKey;
        }

        public async Task<string> GenerateMotivationalMessageAsync()
        {
            string prompt = BuildPrompt();

            var body = new
            {
                contents = new[]
                {
                new {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
            };

            var requestJson = JsonSerializer.Serialize(body);
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={_apiKey}";

            var response = await _httpClient.PostAsync(url, new StringContent(requestJson, Encoding.UTF8, "application/json"));
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new ApplicationException($"Gemini API Error: {response.StatusCode}\n{json}");
            }

            try
            {
                var doc = JsonDocument.Parse(json);
                var text = doc.RootElement
                              .GetProperty("candidates")[0]
                              .GetProperty("content")
                              .GetProperty("parts")[0]
                              .GetProperty("text")
                              .GetString();

                if (string.IsNullOrWhiteSpace(text))
                    throw new Exception("Empty response from Gemini.");

                return text.Trim();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error parsing Gemini response", ex);
            }
        }

        private string BuildPrompt()
        {
            return @"
You are a motivational assistant helping people quit smoking.

Generate one short motivational message (1-2 sentences) to encourage someone to stay committed to quitting smoking today.

The message should be uplifting, positive, and supportive.

Only return the message, with no explanation or extra text.
";
        }
    }
}
