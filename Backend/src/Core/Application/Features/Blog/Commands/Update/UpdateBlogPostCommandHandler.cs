using Chronic.Application.DTOs.Blog;
using Chronic.Application.Interfaces.Blog;
using MediatR;

namespace Chronic.Application.Features.Blog.Commands.Update;

public class UpdateBlogPostCommandHandler : IRequestHandler<UpdateBlogPostCommand, BlogPostDto>
{
    private readonly IBlogRepository _repository;
    public UpdateBlogPostCommandHandler(IBlogRepository repository) => _repository = repository;

    public Task<BlogPostDto> Handle(UpdateBlogPostCommand r, CancellationToken ct)
    {
        BlogPostRules.Validate(r.Title, r.Summary, r.Tags, r.CoverImageUrl);
        return _repository.UpdateAsync(r.Id, r.UserId, r.Title.Trim(), r.Content ?? string.Empty, r.Summary?.Trim() ?? string.Empty,
            BlogPostRules.NormalizeTags(r.Tags), r.Slug,
            string.IsNullOrWhiteSpace(r.CoverImageUrl) ? null : r.CoverImageUrl.Trim(), ct);
    }
}
