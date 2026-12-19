using Adita.Varesma.Domain.Abstractions;
using Microsoft.IdentityModel.Tokens.Experimental;
namespace Adita.Varesma.Application.Common;

public readonly union Outcome<T>(
    T,
    DomainError
);