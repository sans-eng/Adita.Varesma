using Adita.Varesma.Application.Residency.Households.Responses;
using MediatR;

namespace Adita.Varesma.Application.Residency.Households.Requests;

public sealed record ExistsHouseholdByFamilyCardNumberRequest(
    string FamilyCardNumber,
    Guid? ExcludeId = null) : IRequest<ExistsHouseholdByFamilyCardNumberResponse>;