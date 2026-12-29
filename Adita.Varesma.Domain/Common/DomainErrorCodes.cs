namespace Adita.Varesma.Domain.Common;

public static class DomainErrorCodes
{
    public const string ValidationError = "VALIDATION.ERROR";
    public const string DomainRuleViolation = "DOMAIN.RULE_VIOLATION";

    public const string AnnouncementEmptyContent = "ANNOUNCEMENT.EMPTY_CONTENT";
    public const string AnnouncementEmptyTitle = "ANNOUNCEMENT.EMPTY_TITLE";
    public const string AnnouncementNotFound = "ANNOUNCEMENT.NOT_FOUND";

    public const string AssetDuplicateCode = "ASSET.DUPLICATE_CODE";
    public const string AssetInsufficientStock = "ASSET.INSUFFICIENT_STOCK";
    public const string AssetInvalidCode = "ASSET.INVALID_CODE";
    public const string AssetInvalidName = "ASSET.INVALID_NAME";
    public const string AssetInvalidQuantity = "ASSET.INVALID_QUANTITY";
    public const string AssetInvalidRepairQty = "ASSET.INVALID_REPAIR_QTY";
    public const string AssetInvalidReturnQty = "ASSET.INVALID_RETURN_QTY";
    public const string AssetInvalidWriteoffQty = "ASSET.INVALID_WRITEOFF_QTY";
    public const string AssetLocationTooLong = "ASSET.LOCATION_TOO_LONG";
    public const string AssetNotBorrowable = "ASSET.NOT_BORROWABLE";
    public const string AssetNotFound = "ASSET.NOT_FOUND";

    public const string BillAlreadyCancelled = "BILL.ALREADY_CANCELLED";
    public const string BillAlreadyClosed = "BILL.ALREADY_CLOSED";
    public const string BillEmptyNumber = "BILL.EMPTY_NUMBER";
    public const string BillEmptyTitle = "BILL.EMPTY_TITLE";
    public const string BillHasPayments = "BILL.HAS_PAYMENTS";
    public const string BillInvalidAmount = "BILL.INVALID_AMOUNT";
    public const string BillInvalidHousehold = "BILL.INVALID_HOUSEHOLD";
    public const string BillInvalidPaymentAmount = "BILL.INVALID_PAYMENT_AMOUNT";
    public const string BillInvalidPeriodMonth = "BILL.INVALID_PERIOD_MONTH";
    public const string BillNotFound = "BILL.NOT_FOUND";
    public const string BillOverpayment = "BILL.OVERPAYMENT";

    public const string CashBookEmptyDescription = "CASHBOOK.EMPTY_DESCRIPTION";
    public const string CashBookInvalidAccount = "CASHBOOK.INVALID_ACCOUNT";
    public const string CashBookInvalidAmount = "CASHBOOK.INVALID_AMOUNT";

    public const string CashEmptyName = "CASH.EMPTY_NAME";
    public const string CashInactiveAccount = "CASH.INACTIVE_ACCOUNT";
    public const string CashInsufficientBalance = "CASH.INSUFFICIENT_BALANCE";
    public const string CashInvalidAmount = "CASH.INVALID_AMOUNT";
    public const string CashNotFound = "CASH.NOT_FOUND";

    public const string ComplaintAlreadyClosed = "COMPLAINT.ALREADY_CLOSED";
    public const string ComplaintEmptyDescription = "COMPLAINT.EMPTY_DESCRIPTION";
    public const string ComplaintEmptyRejection = "COMPLAINT.EMPTY_REJECTION";
    public const string ComplaintEmptyResolution = "COMPLAINT.EMPTY_RESOLUTION";
    public const string ComplaintEmptyTitle = "COMPLAINT.EMPTY_TITLE";
    public const string ComplaintNoResidentProfile = "COMPLAINT.NO_RESIDENT_PROFILE";
    public const string ComplaintNotFound = "COMPLAINT.NOT_FOUND";

    public const string EventAlreadyCancelled = "EVENT.ALREADY_CANCELLED";
    public const string EventEmptyLocation = "EVENT.EMPTY_LOCATION";
    public const string EventEmptyTitle = "EVENT.EMPTY_TITLE";
    public const string EventInvalidDateRange = "EVENT.INVALID_DATE_RANGE";
    public const string EventNotFound = "EVENT.NOT_FOUND";

    public const string ExpenseEmptyCategory = "EXPENSE.EMPTY_CATEGORY";
    public const string ExpenseEmptyTitle = "EXPENSE.EMPTY_TITLE";
    public const string ExpenseInvalidAmount = "EXPENSE.INVALID_AMOUNT";
    public const string ExpenseInvalidCashAccount = "EXPENSE.INVALID_CASH_ACCOUNT";
    public const string ExpenseInvalidRecorder = "EXPENSE.INVALID_RECORDER";
    public const string ExpenseCashSourceAccountNotFound = "EXPENSE.CASH_SOURCE_ACCOUNT_NOT_FOUND";
    
    public const string HouseholdDuplicateHouseNumber = "HOUSEHOLD.DUPLICATE_HOUSE_NUMBER";
    public const string HouseholdDuplicateFamilyCardNumber = "HOUSEHOLD.DUPLICATE_FAMILY_CARD_NUMBER";
    public const string HouseholdEmptyHouseNumber = "HOUSEHOLD.EMPTY_HOUSE_NUMBER";
    public const string HouseholdEmptyFamilyCardNumber = "HOUSEHOLD.EMPTY_FAMILY_CARD_NUMBER";
    public const string HouseholdNotFound = "HOUSEHOLD.NOT_FOUND";

    public const string LetterCannotCancel = "LETTER.CANNOT_CANCEL";
    public const string LetterDestinationTooLong = "LETTER.DESTINATION_TOO_LONG";
    public const string LetterEmptyNumber = "LETTER.EMPTY_NUMBER";
    public const string LetterEmptyRejection = "LETTER.EMPTY_REJECTION";
    public const string LetterEmptyRenderedContent = "LETTER.EMPTY_RENDERED_CONTENT";
    public const string LetterInvalidApprover = "LETTER.INVALID_APPROVER";
    public const string LetterInvalidResident = "LETTER.INVALID_RESIDENT";
    public const string LetterInvalidStatus = "LETTER.INVALID_STATUS";
    public const string LetterInvalidType = "LETTER.INVALID_TYPE";
    public const string LetterInvalidValidityDate = "LETTER.INVALID_VALIDITY_DATE";
    public const string LetterNotFound = "LETTER.NOT_FOUND";
    public const string LetterNumberTooLong = "LETTER.NUMBER_TOO_LONG";
    public const string LetterPurposeTooLong = "LETTER.PURPOSE_TOO_LONG";

    public const string LoanDuplicateItem = "LOAN.DUPLICATE_ITEM";
    public const string LoanEmptyItems = "LOAN.EMPTY_ITEMS";
    public const string LoanIncompleteReturn = "LOAN.INCOMPLETE_RETURN";
    public const string LoanInvalidApprover = "LOAN.INVALID_APPROVER";
    public const string LoanInvalidBorrower = "LOAN.INVALID_BORROWER";
    public const string LoanInvalidDateRange = "LOAN.INVALID_DATE_RANGE";
    public const string LoanInvalidItemQty = "LOAN.INVALID_ITEM_QTY";
    public const string LoanInvalidNumber = "LOAN.INVALID_NUMBER";
    public const string LoanInvalidPurpose = "LOAN.INVALID_PURPOSE";
    public const string LoanInvalidRejection = "LOAN.INVALID_REJECTION";
    public const string LoanInvalidStatus = "LOAN.INVALID_STATUS";
    public const string LoanItemNotFound = "LOAN.ITEM_NOT_FOUND";
    public const string LoanMismatchReturnQty = "LOAN.MISMATCH_RETURN_QTY";
    public const string LoanNotFound = "LOAN.NOT_FOUND";

    public const string MaintenanceEmptyDescription = "MAINTENANCE.EMPTY_DESCRIPTION";
    public const string MaintenanceInvalidQty = "MAINTENANCE.INVALID_QTY";
    public const string MaintenanceNegativeCost = "MAINTENANCE.NEGATIVE_COST";

    public const string PatrolAlreadyCompleted = "PATROL.ALREADY_COMPLETED";
    public const string PatrolDuplicateDate = "PATROL.DUPLICATE_DATE";
    public const string PatrolDuplicateMember = "PATROL.DUPLICATE_MEMBER";
    public const string PatrolInvalidGroup = "PATROL.INVALID_GROUP";
    public const string PatrolMemberNotFound = "PATROL.MEMBER_NOT_FOUND";
    public const string PatrolNotFound = "PATROL.NOT_FOUND";

    public const string PaymentEmptyRejectionReason = "PAYMENT.EMPTY_REJECTION_REASON";
    public const string PaymentExceedsRemaining = "PAYMENT.EXCEEDS_REMAINING";
    public const string PaymentInvalidAmount = "PAYMENT.INVALID_AMOUNT";
    public const string PaymentInvalidBill = "PAYMENT.INVALID_BILL";
    public const string PaymentInvalidCashAccount = "PAYMENT.INVALID_CASH_ACCOUNT";
    public const string PaymentInvalidStatus = "PAYMENT.INVALID_STATUS";
    public const string PaymentInvalidVerifier = "PAYMENT.INVALID_VERIFIER";
    public const string PaymentNotFound = "PAYMENT.NOT_FOUND";
    public const string PaymentPendingExists = "PAYMENT.PENDING_EXISTS";

    public const string PollAlreadyVoted = "POLL.ALREADY_VOTED";
    public const string PollClosed = "POLL.CLOSED";
    public const string PollDuplicateOption = "POLL.DUPLICATE_OPTION";
    public const string PollEmptyOption = "POLL.EMPTY_OPTION";
    public const string PollEmptyQuestion = "POLL.EMPTY_QUESTION";
    public const string PollEmptySelection = "POLL.EMPTY_SELECTION";
    public const string PollInsufficientOptions = "POLL.INSUFFICIENT_OPTIONS";
    public const string PollInvalidOption = "POLL.INVALID_OPTION";
    public const string PollLocked = "POLL.LOCKED";
    public const string PollNoResidentProfile = "POLL.NO_RESIDENT_PROFILE";
    public const string PollNotFound = "POLL.NOT_FOUND";
    public const string PollSingleChoiceOnly = "POLL.SINGLE_CHOICE_ONLY";

    public const string RecurringBillEmptyTitle = "RECURRING_BILL.EMPTY_TITLE";
    public const string RecurringBillInactive = "RECURRING_BILL.INACTIVE";
    public const string RecurringBillInvalidAmount = "RECURRING_BILL.INVALID_AMOUNT";
    public const string RecurringBillInvalidDueDay = "RECURRING_BILL.INVALID_DUE_DAY";
    public const string RecurringBillNotFound = "RECURRING_BILL.NOT_FOUND";

    public const string ResidentDuplicateNationalId = "RESIDENT.DUPLICATE_NIK";
    public const string ResidentEmptyName = "RESIDENT.EMPTY_NAME";
    public const string ResidentEmptyNationalId = "RESIDENT.EMPTY_NIK";
    public const string ResidentHeadAlreadyExists = "RESIDENT.HEAD_ALREADY_EXISTS";
    public const string ResidentInvalidHousehold = "RESIDENT.INVALID_HOUSEHOLD";
    public const string ResidentInvalidNationalId = "RESIDENT.INVALID_NIK";
    public const string ResidentNameTooLong = "RESIDENT.NAME_TOO_LONG";
    public const string ResidentNoHousehold = "RESIDENT.NO_HOUSEHOLD";
    public const string ResidentNotFound = "RESIDENT.NOT_FOUND";
    public const string ResidentInactive = "RESIDENT.INACTIVE";
    public const string ResidentNationalIdTooLong = "RESIDENT.NIK_TOO_LONG";
    public const string ResidentNationalIdTooShort = "RESIDENT.NIK_TOO_SHORT";
    public const string ResidentHouseholdNotFound = "RESIDENT.HOUSEHOLD_NOT_FOUND";
    public const string CommitteePositionRequired = "COMMITTEE.POSITION_REQUIRED";
    public const string CommitteePeriodRequired = "COMMITTEE.PERIOD_REQUIRED";
    public const string CommitteeMemberAlreadyAssigned = "COMMITTEE.MEMBER_ALREADY_ASSIGNED";
    public const string CommitteeMemberNotFound = "COMMITTEE.MEMBER_NOT_FOUND";
    public const string CommitteeInvalidResident = "COMMITTEE.INVALID_RESIDENT";
    public const string CommitteeResidentInactive = "COMMITTEE.RESIDENT_INACTIVE";

    public const string NeighborhoodProfileNotFound = "NEIGHBORHOOD_PROFILE.NOT_FOUND";
    public const string NeighborhoodProfileAlreadyExist = "NEIGHBORHOOD_PROFILE.ALREADY_EXIST";
}
