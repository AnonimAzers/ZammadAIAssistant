using Domain.Models;

namespace Application.Interfaces
{
    public interface IZammadAPIService
    {
        public Task SendMessageToTicketAsync(Article article, string message);
        public Task<List<Article>> GetArticlesAsync(string ticketId);
    }
}
