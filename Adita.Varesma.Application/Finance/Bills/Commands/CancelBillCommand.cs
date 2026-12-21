using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Finance.Bills;
using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed record CancelBillCommand(Guid BillId) : IRequest<Outcome<Unit, BillError>>;