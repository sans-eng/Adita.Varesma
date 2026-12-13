using Adita.Varesma.Application.Operations.Letters.Responses;
using MediatR;

namespace Adita.Varesma.Application.Operations.Letters.Requests;

public sealed record CountApprovedLettersInYearRequest(
    string TemplateCode,
    int Year) : IRequest<CountApprovedLettersInYearResponse>;