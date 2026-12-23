using Adita.Varesma.Application.Abstractions.Operations.Complaints;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Operations.Complaints.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Requests;

public sealed class GetComplaintDetailByIdRequestHandler(
    IComplaintQueryService complaintQueryService)
    : IRequestHandler<GetComplaintDetailByIdRequest, Outcome<GetComplaintDetailByIdResponse>>
{
    #region Private Fields

    private readonly IComplaintQueryService _complaintQueryService = complaintQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetComplaintDetailByIdResponse>> Handle(
        GetComplaintDetailByIdRequest request,
        CancellationToken cancellationToken)
    {
        var complaint = await _complaintQueryService.GetDetailByIdAsync(
            request.Id,
            cancellationToken);

        return new GetComplaintDetailByIdResponse(complaint);
    }

    #endregion Public Methods
}