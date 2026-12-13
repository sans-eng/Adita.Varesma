using Adita.Varesma.Application.Operations.Complaints;
using Adita.Varesma.Application.Operations.Complaints.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class SubmitComplaintCommandHandler(
    ComplaintManager complaintManager)
    : IRequestHandler<SubmitComplaintCommand, SubmitComplaintResponse>
{
    #region Private Fields

    private readonly ComplaintManager _complaintManager = complaintManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<SubmitComplaintResponse> Handle(
        SubmitComplaintCommand request,
        CancellationToken cancellationToken)
    {
        var id = await _complaintManager.SubmitAsync(
            request.Category,
            request.Title,
            request.Description,
            request.LocationNote,
            request.PhotoPath,
            cancellationToken);

        return new SubmitComplaintResponse(id);
    }

    #endregion Public Methods
}