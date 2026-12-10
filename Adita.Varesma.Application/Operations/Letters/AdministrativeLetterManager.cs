using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Domain.Households;
using Adita.Varesma.Domain.Operations.Letters;
using Adita.Varesma.Domain.Primitives;
using Adita.Varesma.Domain.Resources;

namespace Adita.Varesma.Application.Operations.Letters;

public sealed class AdministrativeLetterManager
{
    #region Private Fields

    private readonly IRepository<AdministrativeLetter> _letterRepository;
    private readonly IRepository<Resident> _residentRepository;
    private readonly IRepository<Household> _householdRepository;
    private readonly ILetterQueryService _letterQueryService;
    private readonly ILetterTemplateProvider _templateProvider;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    #endregion Private Fields

    #region Constructors

    public AdministrativeLetterManager(
        IRepository<AdministrativeLetter> letterRepository,
        IRepository<Resident> residentRepository,
        IRepository<Household> householdRepository,
        ILetterQueryService letterQueryService,
        ILetterTemplateProvider templateProvider,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _letterRepository = letterRepository;
        _residentRepository = residentRepository;
        _householdRepository = householdRepository;
        _letterQueryService = letterQueryService;
        _templateProvider = templateProvider;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    #endregion Constructors

    #region Public Methods

    public async Task<Guid> SubmitAsync(
        Guid residentId,
        LetterType type,
        string? purpose = null,
        string? destination = null,
        string? additionalNotes = null,
        CancellationToken cancellationToken = default)
    {
        var resident = await _residentRepository.GetByIdAsync(residentId, cancellationToken)
            ?? throw new DomainException(DomainMessages.ResidentNotFound, DomainExceptionCodes.ResidentNotFound);

        if (resident.HouseholdId is null)
            throw new DomainException(DomainMessages.ResidentNoHousehold, DomainExceptionCodes.ResidentNoHousehold);

        var letter = new AdministrativeLetter(residentId, type, purpose, destination, additionalNotes);

        _letterRepository.Add(letter);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return letter.Id;
    }

    public async Task ApproveAsync(
        Guid letterId,
        string rtRwCode,
        string? customLetterNumber = null,
        DateOnly? validUntil = null,
        CancellationToken cancellationToken = default)
    {
        var letter = await _letterRepository.GetByIdAsync(letterId, cancellationToken)
            ?? throw new DomainException(DomainMessages.LetterNotFound, DomainExceptionCodes.LetterNotFound);

        var resident = await _residentRepository.GetByIdAsync(letter.ResidentId, cancellationToken)
            ?? throw new DomainException(DomainMessages.ResidentApplicantNotFound, DomainExceptionCodes.ResidentNotFound);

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
            ["Nik"] = resident.NationalId?.Value ?? "-",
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
    }

    public async Task RejectAsync(Guid letterId, string reason, CancellationToken cancellationToken = default)
    {
        var letter = await _letterRepository.GetByIdAsync(letterId, cancellationToken)
            ?? throw new DomainException(DomainMessages.LetterNotFound, DomainExceptionCodes.LetterNotFound);

        letter.Reject(reason);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task CancelAsync(Guid letterId, CancellationToken cancellationToken = default)
    {
        var letter = await _letterRepository.GetByIdAsync(letterId, cancellationToken)
            ?? throw new DomainException(DomainMessages.LetterNotFound, DomainExceptionCodes.LetterNotFound);

        letter.Cancel();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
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