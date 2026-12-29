using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Organization;
using Adita.Varesma.Application.Common;
using Adita.Varesma.Domain.Organization;
using MediatR;

namespace Adita.Varesma.Application.Organization.Commands
{
    public sealed class UpdateNeighborhoodBrandingCommandHandler(INeighborhoodProfileManager neighborhoodProfileManager) :
        ICommandHandler<UpdateNeighborhoodBrandingCommand, Outcome<Unit, NeighborhoodProfileError>>
    {
        #region Private fields
        private readonly INeighborhoodProfileManager _neighborhoodProfileManager = neighborhoodProfileManager;
        #endregion Private fields

        #region Public methods
        public Task<Outcome<Unit, NeighborhoodProfileError>> Handle(UpdateNeighborhoodBrandingCommand request, CancellationToken cancellationToken)
        {
           return _neighborhoodProfileManager.UpdateBrandingAsync(
                request.LogoPath,
                request.StampPath,
                cancellationToken);
        }
        #endregion Public methods
    }
}
