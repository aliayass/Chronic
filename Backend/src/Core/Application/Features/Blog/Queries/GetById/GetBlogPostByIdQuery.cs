using Chronic.Application.DTOs.Blog;
using Chronic.Application.Interfaces.Blog;
using MediatR;

namespace Chronic.Application.Features.Blog.Queries.GetById;

/// <summary>Sahibin kendi yazısı (taslak dahil) — editör için.</summary>
public record GetBlogPostByIdQuery(Guid Id, string UserId) : IRequest<BlogPostDto>;

public class GetBlogPostByIdQueryHandler : IRequestHandler<GetBlogPostByIdQuery, BlogPostDto>
{
    private readonly IBlogRepository _repository;
    public GetBlogPostByIdQueryHandler(IBlogRepository repository) => _repository = repository;

    public Task<BlogPostDto> Handle(GetBlogPostByIdQuery request, CancellationToken ct)
        => _repository.GetByIdAsync(request.Id, request.UserId, ct);
}
