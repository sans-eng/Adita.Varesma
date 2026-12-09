namespace Adita.Varesma.Domain.Operations.Letters;

public enum LetterType
{
    // Surat Pengantar (Referral)
    IdCardReferral = 101,
    FamilyCardCreationReferral = 102,
    FamilyCardUpdateReferral = 103,
    IncomingRelocationReferral = 104,
    OutgoingRelocationReferral = 105,
    ResidentBiodataUpdateReferral = 106,
    BirthCertificateReferral = 107,
    DeathCertificateReferral = 108,
    MarriageReferral = 109,
    DivorceReferral = 110,
    BusinessLicensingReferral = 111,
    UmkmRegistrationReferral = 112,
    PropertyTaxReferral = 113,
    BuildingPermitReferral = 114,
    LandCertificateReferral = 115,
    BuildingRenovationReferral = 116,
    BpjsHealthReferral = 117,
    SocialAssistanceReferral = 118,
    ScholarshipReferral = 119,
    GeneralReferral = 120,

    // Surat Keterangan (Statement)
    ResidenceDomicileStatement = 201,
    BusinessDomicileStatement = 202,
    BusinessStatement = 203,
    LowIncomeStatement = 204
}
