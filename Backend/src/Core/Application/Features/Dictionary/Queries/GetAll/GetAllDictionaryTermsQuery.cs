using Chronic.Application.DTOs.Dictionary;
using MediatR;

namespace Chronic.Application.Features.Dictionary.Queries.GetAll;

public record GetAllDictionaryTermsQuery(string UserId) : IRequest<List<DictionaryTermDto>>;
