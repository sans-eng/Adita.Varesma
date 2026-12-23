using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Operations.Complaints;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Operations.Complaints;
using Adita.Varesma.Domain.Resources;
using MediatR;

namespace Adita.Varesma.Application.Operations.Complaints;

public sealed class ComplaintManager(
    IRepository<Complaint> complaintRepository,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IComplaintManager
{
    #region Private Fields

    private readonly IRepository<Complaint> _complaintRepository = complaintRepository;
    private readonly ICurrentUser _currentUser = currentUser;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, ComplaintError>> SubmitAsync(
        ComplaintCategory category,
        string title,
        string description,
        string? locationNote = null,
        string? photoPath = null,
        CancellationToken cancellationToken = default)
    {
        var residentId = _currentUser.ResidentId;

        if(residentId is not Guid guidResidentId)
        {
            return new ComplaintNoResidentProfileError();
        }

        var complaint = new Complaint(
            guidResidentId,
            category,
            title,
            description,
            locationNote,
            photoPath);

        _complaintRepository.Add(complaint);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return complaint.Id;
    }

    public async Task<Outcome<Unit, ComplaintError>> MarkInProgressAsync(Guid id, string? response = null, CancellationToken cancellationToken = default)
    {
        var complaint = await _complaintRepository.GetByIdAsync(id, cancellationToken);
        if (complaint is null)
        {
            return new ComplaintNotFoundError(id);
        }

        complaint.MarkInProgress(response);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, ComplaintError>> ResolveAsync(Guid id, string resolutionNote, CancellationToken cancellationToken = default)
    {
        var complaint = await _complaintRepository.GetByIdAsync(id, cancellationToken);
        if (complaint is null)
        {
            return new ComplaintNotFoundError(id);
        }

        complaint.Resolve(resolutionNote);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, ComplaintError>> RejectAsync(Guid id, string reason, CancellationToken cancellationToken = default)
    {
        var complaint = await _complaintRepository.GetByIdAsync(id, cancellationToken);
        if (complaint is null)
        {
            return new ComplaintNotFoundError(id);
        }

        complaint.Reject(reason);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    #endregion Public Methods
}