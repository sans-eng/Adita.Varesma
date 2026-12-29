using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Domain.Operations.Letters;

namespace Adita.Varesma.Application.Operations.Letters
{
    public sealed class LetterNumberGenerator(ILetterNumberSequenceResolver sequenceResolver) : ILetterNumberGenerator
    {
        #region Private Fields
        private readonly ILetterNumberSequenceResolver _sequenceResolver = sequenceResolver;
        #endregion Private Fields

        #region Public Methods
        public async Task<string> GenerateAsync(LetterTypeInfo typeInfo, string rtRwCode, DateTime nowUtc, CancellationToken cancellationToken = default)
        {
            var sequence = await _sequenceResolver.ResolveNextSequenceAsync(typeInfo, nowUtc, cancellationToken);
            var year = nowUtc.ToLocalTime().Year;
            var month = ToRomanMonth(nowUtc.ToLocalTime().Month);
            var number = sequence.ToString("D4");
            return $"{number}/{typeInfo.TemplateCode}/{rtRwCode}/{month}/{year}";
        }
        #endregion Public Methods

        #region Private Methods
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
}
