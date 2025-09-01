using Application.Dtos.Article;
using Application.Dtos.Ticket;

namespace Application.Dtos.WebHook
{
    public class WebHookDto
    {
        public TicketDto Ticket { get; set; } 
        public ArticleDto Article { get; set; }
    }
}
