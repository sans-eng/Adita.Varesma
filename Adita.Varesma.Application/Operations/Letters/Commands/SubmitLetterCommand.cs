using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Operations.Letters.Responses;
using Adita.Varesma.Domain.Operations.Letters;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Commands;

public sealed record SubmitLetterCommand(
    Guid ResidentId,
    LetterType Type,
    string? Purpose = null,
    string? Destination = null,
    string? AdditionalNotes = null) : IRequest<Outcome<SubmitLetterResponse, LetterError>>;