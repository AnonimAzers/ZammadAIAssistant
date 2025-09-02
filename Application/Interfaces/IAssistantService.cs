using Domain.Models;

namespace Application.Interfaces
{
    public interface IAssistantService
    {
        public Task<string> GetAnswerAsync(List<Article> articles);
    }
}
