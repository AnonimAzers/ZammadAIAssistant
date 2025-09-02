using Application.Dtos.Article;
using Application.Interfaces;
using Application.Models;
using AutoMapper;
using Domain.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Net.Http.Headers;
using System.Text;

namespace Infrastructure.Services
{
    public class ZammadApiService : IZammadAPIService
    {
        private readonly HttpClient _httpClient;
        private readonly ZammadSettings _settings;
        private readonly IMapper _mapper;
        public ZammadApiService(HttpClient httpClient, IMapper mapper, IOptions<ZammadSettings> options) {
            _httpClient = httpClient;
            _mapper = mapper;
            _settings = options.Value;
        }

        public async Task SendMessageToTicketAsync(Article article, string message)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Token", _settings.ApiToken);

            ArticleSendDto articleDto = _mapper.Map<ArticleSendDto>(article);
            articleDto.Body = message;

            var settings = new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new SnakeCaseNamingStrategy()
                }
            };

            string json = JsonConvert.SerializeObject(articleDto, settings);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var response = await _httpClient.PostAsync($"/api/v1/ticket_articles", content);

            response.EnsureSuccessStatusCode();
        }

        public async Task<List<Article>> GetArticlesAsync(string ticketId)
        {
            return new List<Article>();
        }
    }
}
