using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Organization;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Organization;
using MediatR;

namespace Adita.Varesma.Application.Organization.Commands
{
    public sealed class UpdateNeighborhoodProfileCommandHandler(INeighborhoodProfileManager neighborhoodProfileManager) :
        ICommandHandler<UpdateNeighborhoodProfileCommand, Outcome<Unit, NeighborhoodProfileError>>
    {
        #region Private fields
        private readonly INeighborhoodProfileManager _neighborhoodProfileManager = neighborhoodProfileManager;
        #endregion Private fields

        #region Public methods
        public async Task<Outcome<Unit, NeighborhoodProfileError>> Handle(UpdateNeighborhoodProfileCommand command, CancellationToken cancellationToken)
        {
           return await _neighborhoodProfileManager.UpdateProfileAsync(
                command.RtRwCode,
                command.NeighborhoodName,
                command.SecretariatAddress,
                command.PhoneNumber,
                command.Email,
                cancellationToken);
        }
        #endregion Public methods
    }
}
