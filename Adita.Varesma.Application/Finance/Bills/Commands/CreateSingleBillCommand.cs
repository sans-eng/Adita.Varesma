using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Finance.Bills.Responses;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed record CreateSingleBillCommand(
    Guid HouseholdId,
    string Title,
    int PeriodMonth,
    int PeriodYear,
    decimal Amount,
    DateOnly DueDate) : IRequest<Outcome<CreateSingleBillResponse, BillError>>;