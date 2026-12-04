using MediatR;

namespace Chronic.Application.Features.Dictionary.Commands.Delete;

/// <summary>Terimi soft-delete eder; yoksa, başkasına aitse veya ortaksa <c>false</c> döner.</summary>
public record DeleteDictionaryTermCommand(Guid Id, string UserId) : IRequest<bool>;
