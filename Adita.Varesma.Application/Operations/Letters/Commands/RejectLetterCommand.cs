using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Letters;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed record RejectLetterCommand(
    Guid LetterId,
    string Reason) : IRequest<Outcome<Unit, LetterError>>;