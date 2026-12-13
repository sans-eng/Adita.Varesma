using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed record RejectLetterCommand(
    Guid LetterId,
    string Reason) : IRequest;