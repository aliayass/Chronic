using Chronic.Application.DTOs.Blog;
using Chronic.Application.Interfaces.Blog;
using MediatR;

namespace Chronic.Application.Features.Blog.Queries.GetMine;

public record GetMyBlogPostsQuery(string UserId) : IRequest<List<BlogPostListItemDto>>;

public class GetMyBlogPostsQueryHandler : IRequestHandler<GetMyBlogPostsQuery, List<BlogPostListItemDto>>
{
    private readonly IBlogRepository _repository;
    public GetMyBlogPostsQueryHandler(IBlogRepository repository) => _repository = repository;

    public Task<List<BlogPostListItemDto>> Handle(GetMyBlogPostsQuery request, CancellationToken ct)
        => _repository.GetAllByUserAsync(request.UserId, ct);
}
