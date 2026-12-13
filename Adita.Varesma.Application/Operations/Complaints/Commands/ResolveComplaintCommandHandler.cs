using Adita.Varesma.Application.Operations.Complaints;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class ResolveComplaintCommandHandler(
    ComplaintManager complaintManager)
    : IRequestHandler<ResolveComplaintCommand>
{
    #region Private Fields

    private readonly ComplaintManager _complaintManager = complaintManager;

    #endregion Private Fields

    #region Public Methods

    public async Task Handle(
        ResolveComplaintCommand request,
        CancellationToken cancellationToken)
    {
        await _complaintManager.ResolveAsync(
            request.Id,
            request.ResolutionNote,
            cancellationToken);
    }

    #endregion Public Methods
}