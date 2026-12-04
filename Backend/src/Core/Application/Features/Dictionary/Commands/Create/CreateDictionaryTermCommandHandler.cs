using Chronic.Application.DTOs.Dictionary;
using Chronic.Application.Interfaces.Dictionary;
using MediatR;

namespace Chronic.Application.Features.Dictionary.Commands.Create;

public class CreateDictionaryTermCommandHandler : IRequestHandler<CreateDictionaryTermCommand, DictionaryTermDto>
{
    private readonly IDictionaryRepository _repository;
    public CreateDictionaryTermCommandHandler(IDictionaryRepository repository) => _repository = repository;

    public Task<DictionaryTermDto> Handle(CreateDictionaryTermCommand request, CancellationToken ct)
        => _repository.CreateAsync(request.UserId, request.Term.Trim(), request.Definition.Trim(), request.Category.Trim(), ct);
}
