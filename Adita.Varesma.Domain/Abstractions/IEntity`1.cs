using System.ComponentModel.DataAnnotations;

namespace Adita.Varesma.Domain.Abstractions
{
    public interface IEntity<TKey> : IEntity
       where TKey : notnull
    {
        #region Properties
        [Key]
        TKey Id { get; }
        #endregion Properties
    }
}
