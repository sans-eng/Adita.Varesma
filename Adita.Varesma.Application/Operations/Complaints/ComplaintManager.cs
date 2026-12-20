using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Operations.Complaints;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Operations.Complaints;

public sealed class ComplaintManager
{
    #region Private Fields

    private readonly IRepository<Complaint> _complaintRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    #endregion Private Fields

    #region Constructors

    public ComplaintManager(
        IRepository<Complaint> complaintRepository,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _complaintRepository = complaintRepository;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    #endregion Constructors

    #region Public Methods

    public async Task<Guid> SubmitAsync(
        ComplaintCategory category,
        string title,
        string description,
        string? locationNote = null,
        string? photoPath = null,
        CancellationToken cancellationToken = default)
    {
        var residentId = _currentUser.ResidentId
            ?? throw new DomainException(DomainErrorMessages.ComplaintNoResidentProfile, DomainExceptionCodes.ComplaintNoResidentProfile);

        var complaint = new Complaint(
            residentId,
            category,
            title,
            description,
            locationNote,
            photoPath);

        _complaintRepository.Add(complaint);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return complaint.Id;
    }

    public async Task MarkInProgressAsync(Guid id, string? response = null, CancellationToken cancellationToken = default)
    {
        var complaint = await _complaintRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.ComplaintNotFound, DomainExceptionCodes.ComplaintNotFound);

        complaint.MarkInProgress(response);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ResolveAsync(Guid id, string resolutionNote, CancellationToken cancellationToken = default)
    {
        var complaint = await _complaintRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.ComplaintNotFound, DomainExceptionCodes.ComplaintNotFound);

        complaint.Resolve(resolutionNote);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RejectAsync(Guid id, string reason, CancellationToken cancellationToken = default)
    {
        var complaint = await _complaintRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(DomainErrorMessages.ComplaintNotFound, DomainExceptionCodes.ComplaintNotFound);

        complaint.Reject(reason);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion Public Methods
}