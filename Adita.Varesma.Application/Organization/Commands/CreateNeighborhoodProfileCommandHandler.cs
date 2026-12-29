using Adita.Varesma.Application.Abstractions.Organization;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Organization;
using MediatR;

namespace Adita.Varesma.Application.Organization.Commands
{
    public sealed class CreateNeighborhoodProfileCommandHandler(
        INeighborhoodProfileManager manager)
        : IRequestHandler<CreateNeighborhoodProfileCommand, Outcome<Unit, NeighborhoodProfileError>>
    {
        #region Private Fields
        private readonly INeighborhoodProfileManager _manager = manager;
        #endregion Private Fields

        #region Public Methods
        public Task<Outcome<Unit, NeighborhoodProfileError>> Handle(
            CreateNeighborhoodProfileCommand request,
            CancellationToken cancellationToken)
        {
            return _manager.CreateAsync(
                request.RtRwCode,
                request.NeighborhoodName,
                request.SecretariatAddress,
                request.PhoneNumber,
                request.Email,
                cancellationToken);
        }
        #endregion Public Methods
    }
}
