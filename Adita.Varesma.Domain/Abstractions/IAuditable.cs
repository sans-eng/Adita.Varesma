namespace Adita.Varesma.Domain.Abstractions
{
    public interface IAuditable
    {
        #region Properties
        DateTime CreatedOnUtc { get; }
        string? CreatedBy { get; }
        DateTime? ModifiedOnUtc { get; }
        string? ModifiedBy { get; }
        #endregion Properties
    }
}
