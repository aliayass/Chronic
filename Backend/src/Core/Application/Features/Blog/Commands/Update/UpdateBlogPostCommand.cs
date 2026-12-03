using Chronic.Application.DTOs.Blog;
using MediatR;

namespace Chronic.Application.Features.Blog.Commands.Update;

public record UpdateBlogPostCommand(
    Guid Id,
    string UserId,
    string Title,
    string Content,
    string? Summary,
    string? Tags,
    string? Slug,
    string? CoverImageUrl) : IRequest<BlogPostDto>;
