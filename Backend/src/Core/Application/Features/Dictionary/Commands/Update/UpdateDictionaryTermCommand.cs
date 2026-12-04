using Chronic.Application.DTOs.Dictionary;
using MediatR;

namespace Chronic.Application.Features.Dictionary.Commands.Update;

/// <summary>Terimi günceller; yoksa, başkasına aitse veya ortaksa <c>null</c> döner.</summary>
public record UpdateDictionaryTermCommand(Guid Id, string UserId, string Term, string Definition, string Category) : IRequest<DictionaryTermDto?>;
