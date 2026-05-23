using Chronic.Application.DTOs.Blog;
using Chronic.Application.Interfaces.Blog;
using MediatR;
namespace Chronic.Application.Features.Blog.Queries.GetAll;
public class GetAllBlogPostsQueryHandler : IRequestHandler<GetAllBlogPostsQuery, List<BlogPostDto>>
{
    private readonly IBlogRepository _repository;
    public GetAllBlogPostsQueryHandler(IBlogRepository repository) => _repository = repository;
    public Task<List<BlogPostDto>> Handle(GetAllBlogPostsQuery request, CancellationToken ct)
        => _repository.GetAllAsync(ct);
}
