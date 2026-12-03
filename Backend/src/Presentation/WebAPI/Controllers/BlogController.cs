using Chronic.Application.DTOs.Blog;
using Chronic.Application.Features.Blog.Commands.Create;
using Chronic.Application.Features.Blog.Commands.Delete;
using Chronic.Application.Features.Blog.Commands.SetPublished;
using Chronic.Application.Features.Blog.Commands.Update;
using Chronic.Application.Features.Blog.Queries.GetById;
using Chronic.Application.Features.Blog.Queries.GetBySlug;
using Chronic.Application.Features.Blog.Queries.GetMine;
using Chronic.Application.Features.Blog.Queries.GetPublished;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Chronic.WebAPI.Controllers;

/// <summary>
/// Blog uçları. Okuma uçları (liste + slug) herkese açık ve yalnızca yayınlanmış yazıları döner;
/// "mine" ve yazma uçları oturum ister ve yalnızca yazının sahibine izin verir.
/// Hata eşlemesi ExceptionMiddleware'de: KeyNotFound → 404, InvalidOperation → 400.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BlogController : ControllerBase
{
    private readonly IMediator _mediator;
    public BlogController(IMediator mediator) => _mediator = mediator;
    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // ── Herkese açık ───────────────────────────────────────

    /// <summary>Yayınlanmış yazılar (içerik gövdesi olmadan).</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<BlogPostListItemDto>>> GetPublished(CancellationToken ct)
        => Ok(await _mediator.Send(new GetPublishedBlogPostsQuery(), ct));

    /// <summary>Slug ile yayınlanmış yazı. Her çağrı okunma sayısını 1 artırır.</summary>
    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<ActionResult<BlogPostDto>> GetBySlug(string slug, CancellationToken ct)
        => Ok(await _mediator.Send(new GetBlogPostBySlugQuery(slug), ct));

    // ── Sahibe özel ────────────────────────────────────────

    /// <summary>Kullanıcının tüm yazıları (taslaklar dahil).</summary>
    [HttpGet("mine")]
    public async Task<ActionResult<List<BlogPostListItemDto>>> GetMine(CancellationToken ct)
        => Ok(await _mediator.Send(new GetMyBlogPostsQuery(GetUserId()), ct));

    [HttpGet("mine/{id:guid}")]
    public async Task<ActionResult<BlogPostDto>> GetMineById(Guid id, CancellationToken ct)
        => Ok(await _mediator.Send(new GetBlogPostByIdQuery(id, GetUserId()), ct));

    [HttpPost]
    public async Task<ActionResult<BlogPostDto>> Create([FromBody] CreateBlogPostDto dto, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateBlogPostCommand(
            GetUserId(), dto.Title, dto.Content, dto.Summary, dto.Tags, dto.Slug, dto.CoverImageUrl, dto.IsPublished), ct);
        return CreatedAtAction(nameof(GetMineById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<BlogPostDto>> Update(Guid id, [FromBody] UpdateBlogPostDto dto, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateBlogPostCommand(
            id, GetUserId(), dto.Title, dto.Content, dto.Summary, dto.Tags, dto.Slug, dto.CoverImageUrl), ct));

    /// <summary>Yayınla / yayından kaldır.</summary>
    [HttpPatch("{id:guid}/publish")]
    public async Task<ActionResult<BlogPostDto>> SetPublished(Guid id, [FromBody] SetBlogPostPublishedDto dto, CancellationToken ct)
        => Ok(await _mediator.Send(new SetBlogPostPublishedCommand(id, GetUserId(), dto.IsPublished), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteBlogPostCommand(id, GetUserId()), ct);
        return NoContent();
    }
}
