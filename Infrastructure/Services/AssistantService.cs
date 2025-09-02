using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Application.Interfaces;
using Application.Models;
using Domain.Models;
using Infrastructure.Helpers;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services
{
    class AssistantService : IAssistantService
    {
        private readonly HttpClient _httpClient;
        private readonly AISettings _settings;
        public AssistantService(HttpClient httpClient, IOptions<AISettings> options)
        {
            _httpClient = httpClient;
            _settings = options.Value;
        }

        public async Task<string> GetAnswerAsync(List<Article> articles)
        {
            var requestBody = OpenAICreateBody.CreateOpenAIBody(_settings.ModelName, articles[0].Body, Prompt: _settings.Prompt);
            var content = new StringContent(requestBody, Encoding.UTF8, "application/json");

            using var response = await _httpClient.PostAsync("", content);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            var rawResult = doc.RootElement
                .GetProperty("message")
                .GetProperty("content")
            .GetString() ?? string.Empty;

            rawResult = Regex.Replace(rawResult, @"<think>.*?<\/think>", string.Empty, RegexOptions.Singleline);

            return rawResult;
        }
    }
}
