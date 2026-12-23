using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Operations.Letters;
using Adita.Varesma.Domain.Residency;
using Adita.Varesma.Domain.Resources;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters;

public sealed class AdministrativeLetterManager(
    IRepository<AdministrativeLetter> letterRepository,
    IRepository<Resident> residentRepository,
    IRepository<Household> householdRepository,
    ILetterQueryService letterQueryService,
    ILetterTemplateProvider templateProvider,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IAdministrativeLetterManager
{
    #region Private Fields

    private readonly IRepository<AdministrativeLetter> _letterRepository = letterRepository;
    private readonly IRepository<Resident> _residentRepository = residentRepository;
    private readonly IRepository<Household> _householdRepository = householdRepository;
    private readonly ILetterQueryService _letterQueryService = letterQueryService;
    private readonly ILetterTemplateProvider _templateProvider = templateProvider;
    private readonly ICurrentUser _currentUser = currentUser;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    #endregion Private Fields

    #region Public Methods

    public async Task<Outcome<Guid, LetterError>> SubmitAsync(
        Guid residentId,
        LetterType type,
        string? purpose = null,
        string? destination = null,
        string? additionalNotes = null,
        CancellationToken cancellationToken = default)
    {
        var resident = await _residentRepository.GetByIdAsync(residentId, cancellationToken);
        if(resident is null)
        {
            return new LetterInvalidResidentError(residentId);
        }

        if (resident.HouseholdId is null)
        {
            return new LetterResidentNotInHouseholdError(residentId);
        }

        var letter = new AdministrativeLetter(residentId, type, purpose, destination, additionalNotes);

        _letterRepository.Add(letter);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return letter.Id;
    }

    public async Task<Outcome<Unit, LetterError>> ApproveAsync(
        Guid letterId,
        string rtRwCode,
        string? customLetterNumber = null,
        DateOnly? validUntil = null,
        CancellationToken cancellationToken = default)
    {
        var letter = await _letterRepository.GetByIdAsync(letterId, cancellationToken);
        if (letter is null)
        {
            return new LetterNotFoundError(letterId);
        }

        var resident = await _residentRepository.GetByIdAsync(letter.ResidentId, cancellationToken);
        if(resident is null)
        {
            return new LetterInvalidResidentError(letter.ResidentId);
        }

        var household = resident.HouseholdId.HasValue
            ? await _householdRepository.GetByIdAsync(resident.HouseholdId.Value, cancellationToken)
            : null;

        var typeInfo = LetterCatalog.GetInfo(letter.Type);
        var nowUtc = DateTime.UtcNow;

        var resolvedNumber = string.IsNullOrWhiteSpace(customLetterNumber)
            ? await GenerateLetterNumberAsync(typeInfo, rtRwCode, nowUtc, cancellationToken)
            : customLetterNumber.Trim();

        var resolvedValidUntil = validUntil ?? DateOnly.FromDateTime(nowUtc).AddDays(AdministrativeLetter.DefaultValidityDays);

        var placeholders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["LetterNumber"] = resolvedNumber,
            ["LetterTitle"] = typeInfo.Title,
            ["FullName"] = resident.FullName,
            ["NationalId"] = resident.NationalId?.Value ?? "-",
            ["FamilyCardNumber"] = household?.FamilyCardNumber ?? "-",
            ["HouseNumber"] = household?.HouseNumber ?? "-",
            ["Purpose"] = letter.Purpose,
            ["Destination"] = letter.Destination,
            ["AdditionalNotes"] = letter.AdditionalNotes ?? "-",
            ["ApprovedDate"] = DateOnly.FromDateTime(nowUtc).ToString("dd-MM-yyyy"),
            ["ValidUntil"] = resolvedValidUntil.ToString("dd-MM-yyyy")
        };

        var renderedHtml = await _templateProvider.RenderAsync(typeInfo.TemplateCode, placeholders, cancellationToken);

        letter.Approve(resolvedNumber, renderedHtml, _currentUser.UserId, resolvedValidUntil);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, LetterError>> RejectAsync(Guid letterId, string reason, CancellationToken cancellationToken = default)
    {
        var letter = await _letterRepository.GetByIdAsync(letterId, cancellationToken);
        if (letter is null)
        {
            return new LetterNotFoundError(letterId);
        }

        letter.Reject(reason);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    public async Task<Outcome<Unit, LetterError>> CancelAsync(Guid letterId, CancellationToken cancellationToken = default)
    {
        var letter = await _letterRepository.GetByIdAsync(letterId, cancellationToken);
        if (letter is null)
        {
            return new LetterNotFoundError(letterId);
        }

        letter.Cancel();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    #endregion Public Methods

    #region Private Methods

    private async Task<string> GenerateLetterNumberAsync(
        LetterTypeInfo typeInfo,
        string rtRwCode,
        DateTime nowUtc,
        CancellationToken cancellationToken)
    {
        var sequence = await _letterQueryService.CountApprovedInYearAsync(typeInfo.TemplateCode, nowUtc.Year, cancellationToken) + 1;
        var monthRoman = ToRomanMonth(nowUtc.Month);

        return typeInfo.DefaultNumberFormat
            .Replace("{Seq}", sequence.ToString("D3"))
            .Replace("{RtRw}", rtRwCode.Trim())
            .Replace("{MonthRoman}", monthRoman)
            .Replace("{Year}", nowUtc.Year.ToString());
    }

    private static string ToRomanMonth(int month) => month switch
    {
        1 => "I",
        2 => "II",
        3 => "III",
        4 => "IV",
        5 => "V",
        6 => "VI",
        7 => "VII",
        8 => "VIII",
        9 => "IX",
        10 => "X",
        11 => "XI",
        12 => "XII",
        _ => month.ToString()
    };

    #endregion Private Methods
}