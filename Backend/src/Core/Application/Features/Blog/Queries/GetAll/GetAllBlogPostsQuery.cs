using Chronic.Application.DTOs.Blog;
using MediatR;
namespace Chronic.Application.Features.Blog.Queries.GetAll;
public record GetAllBlogPostsQuery() : IRequest<List<BlogPostDto>>;
