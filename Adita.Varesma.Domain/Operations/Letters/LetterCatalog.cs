namespace Adita.Varesma.Domain.Operations.Letters;

public static class LetterCatalog
{
    #region Constants

    private const string ReferralTemplateCode = "SP";
    private const string ReferralNumberFormat = "{Seq}/SP/{RtRw}/{MonthRoman}/{Year}";
    private const string DefaultVillageDestination = "Kelurahan / Desa";

    #endregion Constants

    #region Private Fields

    private static readonly IReadOnlyList<LetterTypeInfo> _types =
    [
        // --- SURAT PENGANTAR (1 Template Universal: "SP") ---
        new(LetterType.IdCardReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Pembuatan KTP", "Pengurusan KTP elektronik baru atau pengganti",
        "Pengurusan pembuatan KTP elektronik (KTP-el)",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.FamilyCardCreationReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Pembuatan KK", "Pengurusan Kartu Keluarga baru",
        "Pengurusan pembuatan Kartu Keluarga (KK) baru",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.FamilyCardUpdateReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Perubahan KK", "Perubahan anggota atau data Kartu Keluarga",
        "Pengurusan perubahan data / anggota Kartu Keluarga (KK)",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.IncomingRelocationReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Pindah Datang", "Pelaporan penduduk pindah datang dari luar wilayah",
        "Pengurusan surat keterangan pindah datang penduduk",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.OutgoingRelocationReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Pindah Keluar", "Permohonan pindah domisili ke luar wilayah",
        "Pengurusan surat keterangan pindah keluar wilayah",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.ResidentBiodataUpdateReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Perubahan Biodata Penduduk", "Perbaikan atau perubahan biodata kependudukan",
        "Pengurusan perubahan / perbaikan biodata kependudukan",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.BirthCertificateReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Akta Kelahiran", "Pengurusan akta kelahiran anak",
        "Pengurusan pembuatan Akta Kelahiran",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.DeathCertificateReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Akta Kematian", "Pelaporan dan pengurusan akta kematian",
        "Pengurusan pembuatan Akta Kematian",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.MarriageReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Perkawinan", "Administrasi nikah / numpang nikah",
        "Pengurusan administrasi perkawinan / numpang nikah",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.DivorceReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Perceraian", "Keperluan administrasi perceraian",
        "Pengurusan administrasi perceraian",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.BusinessLicensingReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Perizinan Usaha", "Pengantar lingkungan untuk pengurusan izin usaha",
        "Pengurusan perizinan usaha",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.UmkmRegistrationReferral, LetterClassification.Referral, ReferralTemplateCode,
        "NIB / UMKM", "Pendaftaran NIB atau pendataan pelaku UMKM",
        "Pengurusan pendaftaran NIB / pendataan UMKM",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.PropertyTaxReferral, LetterClassification.Referral, ReferralTemplateCode,
        "PBB", "Pengurusan SPPT atau mutasi PBB",
        "Pengurusan administrasi Pajak Bumi dan Bangunan (PBB)",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.BuildingPermitReferral, LetterClassification.Referral, ReferralTemplateCode,
        "PBG", "Pengantar lingkungan untuk Persetujuan Bangunan Gedung",
        "Pengurusan Persetujuan Bangunan Gedung (PBG)",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.LandCertificateReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Sertifikat Tanah", "Pengurusan riwayat tanah atau sertifikat tanah",
        "Pengurusan administrasi sertifikat tanah",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.BuildingRenovationReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Renovasi Bangunan", "Pemberitahuan renovasi bangunan di lingkungan",
        "Pemberitahuan / izin lingkungan renovasi bangunan",
        "Pengurus RT / RW", ReferralNumberFormat),
    new(LetterType.BpjsHealthReferral, LetterClassification.Referral, ReferralTemplateCode,
        "BPJS Kesehatan", "Pengurusan kepesertaan BPJS Kesehatan",
        "Pengurusan administrasi kepesertaan BPJS Kesehatan",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.SocialAssistanceReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Bansos", "Pengajuan atau verifikasi bantuan sosial",
        "Pengurusan pengajuan / verifikasi Bantuan Sosial (Bansos)",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.ScholarshipReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Beasiswa", "Keperluan pengajuan beasiswa",
        "Pengurusan persyaratan pengajuan beasiswa",
        DefaultVillageDestination, ReferralNumberFormat),
    new(LetterType.GeneralReferral, LetterClassification.Referral, ReferralTemplateCode,
        "Keperluan Lain", "Surat pengantar untuk keperluan administrasi lainnya",
        "Keperluan administrasi umum",
        DefaultVillageDestination, ReferralNumberFormat),

    // --- SURAT KETERANGAN (4 Template Spesifik) ---
    new(LetterType.ResidenceDomicileStatement, LetterClassification.Statement, "SKD",
        "Domisili Tempat Tinggal", "Keterangan bahwa warga berdomisili di lingkungan RT/RW",
        "Keterangan domisili tempat tinggal",
        "Instansi Terkait", "{Seq}/SKD/{RtRw}/{MonthRoman}/{Year}"),
    new(LetterType.BusinessDomicileStatement, LetterClassification.Statement, "SKDU",
        "Domisili Usaha", "Keterangan lokasi tempat usaha berada di wilayah RT/RW",
        "Keterangan domisili lokasi usaha",
        "Kelurahan / Instansi Terkait", "{Seq}/SKDU/{RtRw}/{MonthRoman}/{Year}"),
    new(LetterType.BusinessStatement, LetterClassification.Statement, "SKU",
        "SK Usaha", "Keterangan bahwa warga benar memiliki dan menjalankan usaha",
        "Keterangan kepemilikan dan kegiatan usaha",
        "Kelurahan / Bank / Instansi Terkait", "{Seq}/SKU/{RtRw}/{MonthRoman}/{Year}"),
    new(LetterType.LowIncomeStatement, LetterClassification.Statement, "SKTM",
        "SK Tidak Mampu", "Keterangan kondisi ekonomi tidak mampu untuk keringanan/bantuan",
        "Keterangan tidak mampu untuk keringanan biaya / bantuan sosial",
        DefaultVillageDestination, "{Seq}/SKTM/{RtRw}/{MonthRoman}/{Year}")
    ];

    private static readonly IReadOnlyDictionary<LetterType, LetterTypeInfo> _typeMap =
        _types.ToDictionary(t => t.Type);

    private static readonly IReadOnlyList<LetterClassificationInfo> _classifications =
    [
        new(LetterClassification.Referral, "Surat Pengantar",
        "Surat pengantar RT/RW untuk pengurusan administrasi ke kelurahan atau instansi lain",
        _types.Count(t => t.Classification == LetterClassification.Referral)),
    new(LetterClassification.Statement, "Surat Keterangan",
        "Surat keterangan resmi dari pengurus RT/RW terkait domisili, usaha, atau kondisi warga",
        _types.Count(t => t.Classification == LetterClassification.Statement))
    ];

    #endregion Private Fields

    #region Public Properties

    public static IReadOnlyList<LetterClassificationInfo> Classifications => _classifications;

    public static IReadOnlyList<LetterTypeInfo> AllTypes => _types;

    #endregion Public Properties

    #region Public Methods

    public static LetterTypeInfo GetInfo(LetterType type) =>
        _typeMap.TryGetValue(type, out var info)
            ? info
            : throw new ArgumentOutOfRangeException(nameof(type), type, "Jenis surat tidak terdaftar di katalog.");

    public static IReadOnlyList<LetterTypeInfo> GetByClassification(LetterClassification classification) =>
        _types.Where(t => t.Classification == classification).ToList();

    #endregion Public Methods
}
