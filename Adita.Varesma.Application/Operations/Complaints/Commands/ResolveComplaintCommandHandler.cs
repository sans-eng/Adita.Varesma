using Adita.Varesma.Application.Abstractions.Operations.Complaints;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Operations.Complaints;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class ResolveComplaintCommandHandler(
    IComplaintManager complaintManager)
    : IRequestHandler<ResolveComplaintCommand, Outcome<Unit, ComplaintError>>
{
    #region Private Fields

    private readonly IComplaintManager _complaintManager = complaintManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Unit, ComplaintError>> Handle(
        ResolveComplaintCommand request,
        CancellationToken cancellationToken)
    {
        return await _complaintManager.ResolveAsync(
            request.Id,
            request.ResolutionNote,
            cancellationToken);
    }

    #endregion Public Methods
}