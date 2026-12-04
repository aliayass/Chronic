using Chronic.Application.Interfaces.Dictionary;
using MediatR;

namespace Chronic.Application.Features.Dictionary.Commands.Delete;

public class DeleteDictionaryTermCommandHandler : IRequestHandler<DeleteDictionaryTermCommand, bool>
{
    private readonly IDictionaryRepository _repository;
    public DeleteDictionaryTermCommandHandler(IDictionaryRepository repository) => _repository = repository;

    public Task<bool> Handle(DeleteDictionaryTermCommand request, CancellationToken ct)
        => _repository.DeleteAsync(request.Id, request.UserId, ct);
}
