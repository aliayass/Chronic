using Chronic.Application.DTOs.Dictionary;
using Chronic.Application.Interfaces.Dictionary;
using MediatR;

namespace Chronic.Application.Features.Dictionary.Queries.GetAll;

public class GetAllDictionaryTermsQueryHandler : IRequestHandler<GetAllDictionaryTermsQuery, List<DictionaryTermDto>>
{
    private readonly IDictionaryRepository _repository;
    public GetAllDictionaryTermsQueryHandler(IDictionaryRepository repository) => _repository = repository;

    public Task<List<DictionaryTermDto>> Handle(GetAllDictionaryTermsQuery request, CancellationToken ct)
        => _repository.GetAllAsync(request.UserId, ct);
}
