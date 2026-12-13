using Adita.Varesma.Application.Finance.Payments;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Adita.Varesma.Application.Finance.Payments.Commands;

public sealed class RejectPaymentCommandHandler(
	PaymentManager paymentManager)
	: IRequestHandler<RejectPaymentCommand>
{
	#region Private Fields

	private readonly PaymentManager _paymentManager = paymentManager;

	#endregion Private Fields

	#region Public Methods

	public async Task Handle(
		RejectPaymentCommand request,
		CancellationToken cancellationToken)
	{
		await _paymentManager.RejectAsync(
			request.PaymentId,
			request.Reason,
			cancellationToken);
	}

	#endregion Public Methods
}