using Adita.Varesma.Domain.Households;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adita.Varesma.Application.Households
{
    public sealed record ResidentSummaryDto(
     Guid Id,
     string FullName,
     string Nik,
     FamilyRole Role);
}
