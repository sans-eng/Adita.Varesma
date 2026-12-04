using System.ComponentModel.DataAnnotations;

namespace Adita.Varesma.Domain.Abstractions.Entities
{
    public interface IEntity<TKey> : IEntity
        where TKey : IEquatable<TKey>
    {
        #region Properties
        [Key]
        TKey Id { get; set; }
        #endregion Properties
    }
}
