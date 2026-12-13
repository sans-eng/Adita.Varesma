using MediatR;

namespace Adita.Varesma.Application.Finance.Bills.Commands;

public sealed record CancelBillCommand(Guid BillId) : IRequest;