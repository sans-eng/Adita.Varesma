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

            RuleFor(x => x.Status)
                .IsInEnum()
                .When(x => x.Status.HasValue)
                .WithMessage(ValidationMessages.InvalidPollStatus);

            RuleFor(x => x.ClosesToUtc)
                .GreaterThanOrEqualTo(x => x.ClosesFromUtc!.Value)
                .When(x => x.ClosesFromUtc.HasValue && x.ClosesToUtc.HasValue)
                .WithMessage(ValidationMessages.InvalidFilterDateRange);

            RuleFor(x => x.MinTotalVotes)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinTotalVotes.HasValue)
                .WithMessage(ValidationMessages.MinTotalVotesMustBeGreaterThanOrEqualToZero);

            RuleFor(x => x.MaxTotalVotes)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MaxTotalVotes.HasValue)
                .WithMessage(ValidationMessages.MaxTotalVotesMustBeGreaterThanOrEqualToZero);

            RuleFor(x => x.MinTotalVotes)
                .LessThanOrEqualTo(x => x.MaxTotalVotes!.Value)
                .When(x => x.MinTotalVotes.HasValue && x.MaxTotalVotes.HasValue)
                .WithMessage(ValidationMessages.MinTotalVotesMustBeLessThanOrEqualToMaxTotalVotes);
        }
        #endregion Constructor
    }
}
