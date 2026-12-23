using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Operations.Letters.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Requests;

public sealed record GetLetterDetailByIdRequest(
    Guid Id) : IRequest<Outcome<GetLetterDetailByIdResponse>>;