using Adita.Varesma.Application.Common;
using Adita.Varesma.Application.Organization.Responses;
using MediatR;

namespace Adita.Varesma.Application.Organization.Requests
{
    public sealed record GetNeighborhoodProfileRequest : IRequest<Outcome<GetNeighborhoodProfileResponse>>;
}
