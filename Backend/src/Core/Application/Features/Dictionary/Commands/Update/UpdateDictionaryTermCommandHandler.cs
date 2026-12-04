using Chronic.Application.DTOs.Dictionary;
using Chronic.Application.Interfaces.Dictionary;
using MediatR;

namespace Chronic.Application.Features.Dictionary.Commands.Update;

public class UpdateDictionaryTermCommandHandler : IRequestHandler<UpdateDictionaryTermCommand, DictionaryTermDto?>
{
    private readonly IDictionaryRepository _repository;
    public UpdateDictionaryTermCommandHandler(IDictionaryRepository repository) => _repository = repository;

    public Task<DictionaryTermDto?> Handle(UpdateDictionaryTermCommand request, CancellationToken ct)
        => _repository.UpdateAsync(request.Id, request.UserId, request.Term.Trim(), request.Definition.Trim(), request.Category.Trim(), ct);
}
