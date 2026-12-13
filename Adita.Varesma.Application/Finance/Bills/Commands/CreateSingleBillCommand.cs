using Adita.Varesma.Application.Finance.Bills.Responses;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed record CreateSingleBillCommand(
    Guid HouseholdId,
    string Title,
    int PeriodMonth,
    int PeriodYear,
    decimal Amount,
    DateOnly DueDate) : IRequest<CreateSingleBillResponse>;