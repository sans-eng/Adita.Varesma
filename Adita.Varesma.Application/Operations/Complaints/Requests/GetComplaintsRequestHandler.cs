using Adita.Varesma.Application.Abstractions.Operations.Complaints;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Operations.Complaints.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Requests;

public sealed class GetComplaintsRequestHandler(
    IComplaintQueryService complaintQueryService)
    : IRequestHandler<GetComplaintsRequest, Outcome<GetComplaintsResponse>>
{
    #region Private Fields

    private readonly IComplaintQueryService _complaintQueryService = complaintQueryService;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<GetComplaintsResponse>> Handle(
        GetComplaintsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _complaintQueryService.GetPagedAsync(
            request.Filter,
            cancellationToken);

        return new GetComplaintsResponse(result);
    }

    #endregion Public Methods
}