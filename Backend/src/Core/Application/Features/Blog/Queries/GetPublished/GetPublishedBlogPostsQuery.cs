using Chronic.Application.DTOs.Blog;
using Chronic.Application.Interfaces.Blog;
using MediatR;

namespace Chronic.Application.Features.Blog.Queries.GetPublished;

public record GetPublishedBlogPostsQuery() : IRequest<List<BlogPostListItemDto>>;

public class GetPublishedBlogPostsQueryHandler : IRequestHandler<GetPublishedBlogPostsQuery, List<BlogPostListItemDto>>
{
    private readonly IBlogRepository _repository;
    public GetPublishedBlogPostsQueryHandler(IBlogRepository repository) => _repository = repository;

    public Task<List<BlogPostListItemDto>> Handle(GetPublishedBlogPostsQuery request, CancellationToken ct)
        => _repository.GetPublishedAsync(ct);
}
