using Adita.Varesma.Application.Common.Pagination;
using Adita.Varesma.Application.Resources;
using FluentValidation;

namespace Adita.Varesma.Application.Community.Polls
{
    public class PollQueryFilterValidator : AbstractValidator<PollQueryFilter>
    {
        #region Constructor
        public PollQueryFilterValidator()
        {
            Include(new PaginatedFilterValidator<PollQueryFilter>());

            RuleFor(x => x.Question)
                .MaximumLength(150)
                .When(x => !string.IsNullOrWhiteSpace(x.Question))
                .WithMessage(ValidationMessages.QuestionFilterExceedMaxLength);

            RuleFor(x => x.MinTotalVotes)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinTotalVotes.HasValue)
                .WithMessage(ValidationMessages.MinTotalVotesMustBeGreaterThanOrEqualToZero);
        }
        #endregion Constructor
    }
}
