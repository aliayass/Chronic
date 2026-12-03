using Chronic.Application.DTOs.Blog;
using MediatR;

namespace Chronic.Application.Features.Blog.Commands.SetPublished;

public record SetBlogPostPublishedCommand(Guid Id, string UserId, bool IsPublished) : IRequest<BlogPostDto>;
