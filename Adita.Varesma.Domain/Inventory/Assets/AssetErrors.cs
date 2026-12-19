namespace Adita.Varesma.Domain.Inventory.Assets;

using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Common;
using Adita.Varesma.Domain.Resources;

public abstract record AssetError(string Code, string Message) : DomainError(Code, Message);

public sealed record AssetDuplicateCodeError(string CodeValue)
    : AssetError(DomainErrorCodes.AssetDuplicateCode, string.Format(DomainErrorMessages.AssetDuplicateCode, CodeValue));

public sealed record AssetInsufficientStockError(int AvailableQuantity, int RequestedQuantity)
    : AssetError(DomainErrorCodes.AssetInsufficientStock, string.Format(DomainErrorMessages.AssetInsufficientStock, AvailableQuantity, RequestedQuantity));

public sealed record AssetInvalidCodeError()
    : AssetError(DomainErrorCodes.AssetInvalidCode, DomainErrorMessages.AssetInvalidCode);

public sealed record AssetInvalidNameError()
    : AssetError(DomainErrorCodes.AssetInvalidName, DomainErrorMessages.AssetInvalidName);

public sealed record AssetInvalidQuantityError()
    : AssetError(DomainErrorCodes.AssetInvalidQuantity, DomainErrorMessages.AssetInvalidQuantity);

public sealed record AssetInvalidRepairQtyError()
    : AssetError(DomainErrorCodes.AssetInvalidRepairQty, DomainErrorMessages.AssetInvalidRepairQty);

public sealed record AssetInvalidReturnQtyError()
    : AssetError(DomainErrorCodes.AssetInvalidReturnQty, DomainErrorMessages.AssetInvalidReturnQty);

public sealed record AssetInvalidWriteoffQtyError()
    : AssetError(DomainErrorCodes.AssetInvalidWriteoffQty, DomainErrorMessages.AssetInvalidWriteoffQty);

public sealed record AssetLocationTooLongError(int MaxLength)
    : AssetError(DomainErrorCodes.AssetLocationTooLong, string.Format(DomainErrorMessages.AssetLocationTooLong, MaxLength));

public sealed record AssetNotBorrowableError(Guid AssetId)
    : AssetError(DomainErrorCodes.AssetNotBorrowable, string.Format(DomainErrorMessages.AssetNotBorrowable, AssetId));

public sealed record AssetNotFoundError(Guid AssetId)
    : AssetError(DomainErrorCodes.AssetNotFound, string.Format(DomainErrorMessages.AssetNotFound, AssetId));