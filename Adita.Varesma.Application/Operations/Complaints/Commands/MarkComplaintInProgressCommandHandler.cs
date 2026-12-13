using Adita.Varesma.Application.Operations.Complaints;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class MarkComplaintInProgressCommandHandler(
    ComplaintManager complaintManager)
    : IRequestHandler<MarkComplaintInProgressCommand>
{
    #region Private Fields

    private readonly ComplaintManager _complaintManager = complaintManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        MarkComplaintInProgressCommand request,
        CancellationToken cancellationToken)
    {
        await _complaintManager.MarkInProgressAsync(
            request.Id,
            request.Response,
            cancellationToken);
    }

    #endregion Public Methods
}