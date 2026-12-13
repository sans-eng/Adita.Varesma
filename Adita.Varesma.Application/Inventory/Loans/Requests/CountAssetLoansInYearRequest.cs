using Adita.Varesma.Application.Inventory.Loans.Responses;
using MediatR;

namespace Adita.Varesma.Application.Inventory.Loans.Requests;

public sealed record CountAssetLoansInYearRequest(
    int Year) : IRequest<CountAssetLoansInYearResponse>;