using Adita.Varesma.Application.Operations.Complaints;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class RejectComplaintCommandHandler(
    ComplaintManager complaintManager)
    : IRequestHandler<RejectComplaintCommand>
{
    #region Private Fields

    private readonly ComplaintManager _complaintManager = complaintManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        RejectComplaintCommand request,
        CancellationToken cancellationToken)
    {
        await _complaintManager.RejectAsync(
            request.Id,
            request.Reason,
            cancellationToken);
    }

    #endregion Public Methods
}