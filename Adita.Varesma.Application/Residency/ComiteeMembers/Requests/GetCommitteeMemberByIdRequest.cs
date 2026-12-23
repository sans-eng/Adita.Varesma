using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Residency.ComiteeMembers.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.ComiteeMembers.Requests;

public sealed record GetCommitteeMemberByIdRequest(
    Guid Id) : IRequest<Outcome<GetCommitteeMemberByIdResponse>>;