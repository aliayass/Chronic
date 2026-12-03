using Chronic.Application.DTOs.Blog;
using Chronic.Application.Interfaces.Blog;
using MediatR;

namespace Chronic.Application.Features.Blog.Queries.GetBySlug;

/// <summary>Herkese açık okuma — yalnızca yayınlanmış yazılar. Bulunamazsa 404.</summary>
public record GetBlogPostBySlugQuery(string Slug, bool IncrementViews = true) : IRequest<BlogPostDto>;

public class GetBlogPostBySlugQueryHandler : IRequestHandler<GetBlogPostBySlugQuery, BlogPostDto>
{
    private readonly IBlogRepository _repository;
    public GetBlogPostBySlugQueryHandler(IBlogRepository repository) => _repository = repository;

    public async Task<BlogPostDto> Handle(GetBlogPostBySlugQuery request, CancellationToken ct)
        => await _repository.GetPublishedBySlugAsync(request.Slug, request.IncrementViews, ct)
           ?? throw new KeyNotFoundException("Yazı bulunamadı.");
}
