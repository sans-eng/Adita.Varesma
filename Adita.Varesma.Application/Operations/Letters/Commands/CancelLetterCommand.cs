using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed record CancelLetterCommand(Guid LetterId) : IRequest;