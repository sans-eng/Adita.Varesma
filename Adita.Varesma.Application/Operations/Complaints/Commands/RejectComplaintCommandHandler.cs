using Adita.Varesma.Application.Abstractions.Operations.Complaints;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Complaints;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class RejectComplaintCommandHandler(
    IComplaintManager complaintManager)
    : IRequestHandler<RejectComplaintCommand, Outcome<Unit, ComplaintError>>
{
    #region Private Fields

    private readonly IComplaintManager _complaintManager = complaintManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, ComplaintError>> Handle(
        RejectComplaintCommand request,
        CancellationToken cancellationToken)
    {
        return await _complaintManager.RejectAsync(
            request.Id,
            request.Reason,
            cancellationToken);
    }

    #endregion Public Methods
}