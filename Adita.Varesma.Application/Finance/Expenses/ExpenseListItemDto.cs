namespace Adita.Varesma.Application.Finance.Expenses;

public sealed record ExpenseListItemDto(
    Guid Id,
    Guid CashAccountId,
    string CashAccountName,
    string Category,
    string Title,
    decimal Amount,
    DateOnly ExpenseDate,
    string? ReceiptImagePath);