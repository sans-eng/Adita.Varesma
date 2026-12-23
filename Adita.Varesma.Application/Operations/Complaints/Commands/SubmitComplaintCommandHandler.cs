using Adita.Varesma.Application.Abstractions.Operations.Complaints;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Operations.Complaints;
using Adita.Varesma.Application.Operations.Complaints.Responses;
using Adita.Varesma.Domain.Operations.Complaints;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints.Commands;

public sealed class SubmitComplaintCommandHandler(
    IComplaintManager complaintManager)
    : IRequestHandler<SubmitComplaintCommand, Outcome<SubmitComplaintResponse, ComplaintError>>
{
    #region Private Fields

    private readonly IComplaintManager _complaintManager = complaintManager;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<SubmitComplaintResponse, ComplaintError>> Handle(
        SubmitComplaintCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _complaintManager.SubmitAsync(
            request.Category,
            request.Title,
            request.Description,
            request.LocationNote,
            request.PhotoPath,
            cancellationToken);

        return result.Map(complaint => new SubmitComplaintResponse(complaint));
    }

    #endregion Public Methods
}