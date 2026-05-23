using Chronic.Application.DTOs.Blog;
using MediatR;
namespace Chronic.Application.Features.Blog.Commands.Create;
public record CreateBlogPostCommand(string Title, string Content, string UserId) : IRequest<BlogPostDto>;
