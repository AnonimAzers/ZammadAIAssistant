using Domain.Models;

namespace Application.Interfaces
{
    public interface IZammadAPIService
    {
        public Task SendMessageToTicket(string ticketId, string message);
        public Task<List<Article>> GetArticles(string ticketId);
    }
}
