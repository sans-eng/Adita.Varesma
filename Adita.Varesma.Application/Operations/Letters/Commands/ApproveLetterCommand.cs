using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Letters;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed record ApproveLetterCommand(
    Guid LetterId,
    string RtRwCode,
    string? CustomLetterNumber = null,
    DateOnly? ValidUntil = null) : IRequest<Outcome<Unit, LetterError>>;