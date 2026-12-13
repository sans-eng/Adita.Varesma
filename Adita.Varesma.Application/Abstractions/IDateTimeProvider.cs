namespace Adita.Varesma.Application.Abstractions;

public interface IDateTimeProvider
{
    #region Properties

    DateTime UtcNow { get; }

    DateOnly Today { get; }

    #endregion Properties
}