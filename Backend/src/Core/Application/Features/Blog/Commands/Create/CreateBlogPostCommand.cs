using Chronic.Application.DTOs.Blog;
using MediatR;

namespace Chronic.Application.Features.Blog.Commands.Create;

public record CreateBlogPostCommand(
    string UserId,
    string Title,
    string Content,
    string? Summary,
    string? Tags,
    string? Slug,
    string? CoverImageUrl,
    bool IsPublished) : IRequest<BlogPostDto>;
