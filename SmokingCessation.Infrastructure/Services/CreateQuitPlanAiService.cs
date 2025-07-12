using System.Net.Http;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using SmokingCessation.Domain.Interfaces.AIGeneric;
using SmokingCessation.Domain.Options;

namespace SmokingCessation.Infrastructure.Services
{
    public class CreateQuitPlanAiService : ICreateQuitPlanAiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public CreateQuitPlanAiService(
            IHttpClientFactory httpClientFactory,
            IOptions<OpenAiOptions> openAiOptions)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.Timeout = TimeSpan.FromMinutes(3);
            _apiKey = openAiOptions.Value.ApiKey;
        }

        public async Task<CreateQuitPlanceRequest> GeneratePhrasesAsync(CreateQuitPlanWithAI request)
        {
            string prompt = BuildPrompt(request);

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

                
                int jsonStart = text.IndexOf('{');
                int jsonEnd = text.LastIndexOf('}');
                if (jsonStart == -1 || jsonEnd == -1 || jsonEnd <= jsonStart)
                    throw new Exception("Could not locate valid JSON in the response.");

                string jsonOnly = text.Substring(jsonStart, jsonEnd - jsonStart + 1);

                var result = JsonSerializer.Deserialize<CreateQuitPlanceRequest>(jsonOnly, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (result == null)
                    throw new Exception("Failed to parse JSON to result.");

                return result;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error parsing Gemini response", ex);
            }
        }

        private string BuildPrompt(CreateQuitPlanWithAI input)
        {
            return $@"
You are helping to create a personalized quit-smoking plan for an app user.

User input:
- Reason: {input.Reason}
- Start Date: {input.StartDate:yyyy-MM-dd}
- Target Quit Date: {input.TargetQuitDate:yyyy-MM-dd}
- Number of Phases: {input.PhraseCount}

Instructions:
- Divide the quit journey into {input.PhraseCount} equal time phases.
- Each phase should include: 
  - Name (e.g. Phase 1, Final Phase),
  - Description (motivation from their reason),
  - PhaseNumber,
  - StartDate,
  - EndDate,
  - CigarettesPerDay (decrease gradually to 0).

Return response in the following **valid JSON** format only (no explanation or extra text):

{{
  ""Reason"": ""..."",
  ""StartDate"": ""yyyy-MM-dd"",
  ""TargetQuitDate"": ""yyyy-MM-dd"",
  ""QuitPlanPhrases"": [
    {{
      ""Name"": ""Phase 1"",
      ""Description"": ""..."",
      ""PhaseNumber"": 1,
      ""StartDate"": ""yyyy-MM-dd"",
      ""EndDate"": ""yyyy-MM-dd"",
      ""CigarettesPerDay"": 10
    }}
  ]
}}
";
        }
    }
}
