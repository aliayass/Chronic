using MediatR;

namespace Chronic.Application.Features.Blog.Commands.Delete;

public record DeleteBlogPostCommand(Guid Id, string UserId) : IRequest;
