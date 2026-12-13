namespace Adita.Varesma.Application.Community.Polls.Responses;

public sealed record GetPollDetailByIdResponse(
    PollDetailDto? Poll);