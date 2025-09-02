using Application.Dtos.Article;
using Domain.Models;
using AutoMapper;

namespace Application.Mapping
{
    class ArticleMapping : Profile
    {
        public ArticleMapping() {
            CreateMap<ArticleDto, Article>();
            CreateMap<Article, ArticleSendDto>()
                .ForMember(dest => dest.Sender, opt => opt.MapFrom(src => "Agent"));
        }
    }
}
