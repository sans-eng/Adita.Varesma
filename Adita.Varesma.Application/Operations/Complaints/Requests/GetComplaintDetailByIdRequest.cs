using Adita.Varesma.Application.Operations.Complaints.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Requests;

public sealed record GetComplaintDetailByIdRequest(
    Guid Id) : IRequest<GetComplaintDetailByIdResponse>;