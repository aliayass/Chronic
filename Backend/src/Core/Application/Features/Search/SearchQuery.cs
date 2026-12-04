using Chronic.Application.DTOs.Search;
using Chronic.Application.Interfaces.Search;
using MediatR;

namespace Chronic.Application.Features.Search;

public record SearchQuery(string UserId, string Query, int PerTypeLimit) : IRequest<List<SearchResultDto>>;

public class SearchQueryHandler : IRequestHandler<SearchQuery, List<SearchResultDto>>
{
    private readonly ISearchService _search;
    public SearchQueryHandler(ISearchService search) => _search = search;

    public Task<List<SearchResultDto>> Handle(SearchQuery request, CancellationToken ct)
        => _search.SearchAsync(request.UserId, request.Query.Trim(), request.PerTypeLimit, ct);
}
