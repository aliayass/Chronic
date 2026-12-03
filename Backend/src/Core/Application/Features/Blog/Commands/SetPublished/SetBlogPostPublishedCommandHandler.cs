using Chronic.Application.DTOs.Blog;
using Chronic.Application.Interfaces.Blog;
using MediatR;

namespace Chronic.Application.Features.Blog.Commands.SetPublished;

public class SetBlogPostPublishedCommandHandler : IRequestHandler<SetBlogPostPublishedCommand, BlogPostDto>
{
    private readonly IBlogRepository _repository;
    public SetBlogPostPublishedCommandHandler(IBlogRepository repository) => _repository = repository;

    public Task<BlogPostDto> Handle(SetBlogPostPublishedCommand request, CancellationToken ct)
        => _repository.SetPublishedAsync(request.Id, request.UserId, request.IsPublished, ct);
}
