using Chronic.Application.DTOs.Blog;
using Chronic.Application.Interfaces.Blog;
using MediatR;

namespace Chronic.Application.Features.Blog.Commands.Create;

public class CreateBlogPostCommandHandler : IRequestHandler<CreateBlogPostCommand, BlogPostDto>
{
    private readonly IBlogRepository _repository;
    public CreateBlogPostCommandHandler(IBlogRepository repository) => _repository = repository;

    public Task<BlogPostDto> Handle(CreateBlogPostCommand r, CancellationToken ct)
    {
        BlogPostRules.Validate(r.Title, r.Summary, r.Tags, r.CoverImageUrl);
        return _repository.CreateAsync(r.UserId, r.Title.Trim(), r.Content ?? string.Empty, r.Summary?.Trim() ?? string.Empty,
            BlogPostRules.NormalizeTags(r.Tags), r.Slug, NullIfEmpty(r.CoverImageUrl), r.IsPublished, ct);
    }

    private static string? NullIfEmpty(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
