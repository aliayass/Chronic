using Chronic.Application.Interfaces.Blog;
using MediatR;

namespace Chronic.Application.Features.Blog.Commands.Delete;

public class DeleteBlogPostCommandHandler : IRequestHandler<DeleteBlogPostCommand>
{
    private readonly IBlogRepository _repository;
    public DeleteBlogPostCommandHandler(IBlogRepository repository) => _repository = repository;

    public Task Handle(DeleteBlogPostCommand request, CancellationToken ct)
        => _repository.DeleteAsync(request.Id, request.UserId, ct);
}
