using Chronic.Application.DTOs.Dictionary;
using MediatR;

namespace Chronic.Application.Features.Dictionary.Commands.Create;

public record CreateDictionaryTermCommand(string UserId, string Term, string Definition, string Category) : IRequest<DictionaryTermDto>;
