namespace Adita.Varesma.Models
{
    public class DashboardViewModel
    {
        public int TotalResidents { get; init; }
        public int TotalFamilies { get; init; }
        public int TotalHouses { get; init; }
        public int HousesPaidDues { get; init; }
        public decimal DuesAmountThisMonth { get; init; }
        public decimal CashBalance { get; init; }
        public int EventsThisMonth { get; init; }
        public IReadOnlyList<string> MonthLabels { get; init; } = [];
        public IReadOnlyList<decimal> CashBalanceByMonth { get; init; } = [];
        public IReadOnlyList<decimal> IncomeByMonth { get; init; } = [];

        public IReadOnlyList<string> AgeGroupLabels { get; init; } = [];
        public IReadOnlyList<int> MaleByAgeGroup { get; init; } = [];
        public IReadOnlyList<int> FemaleByAgeGroup { get; init; } = [];
        public IReadOnlyList<string> ExpenseCategoryLabels { get; init; } = [];
        public IReadOnlyList<decimal> ExpenseByCategory { get; init; } = [];
        public IReadOnlyList<string> ComplaintStatusLabels { get; init; } = [];
        public IReadOnlyList<int> ComplaintsByStatus { get; init; } = [];

        public IReadOnlyList<AnnouncementItem> Announcements { get; init; } = [];
        public IReadOnlyList<UpcomingEventItem> UpcomingEvents { get; init; } = [];
        public PollSummary? ActivePoll { get; init; }
        public IReadOnlyList<PatrolShiftItem> PatrolSchedule { get; init; } = [];

        public double DuesPercentage => TotalHouses == 0 ? 0 : Math.Round(HousesPaidDues * 100d / TotalHouses, 1);
    }

    public record AnnouncementItem(string Title, string Summary, string Category, DateTime PublishedOn);

    public record UpcomingEventItem(string Title, string Location, DateTime Start);

    public record PollOption(string Text, int Votes);

    public record PollSummary(string Question, DateTime ClosesOn, IReadOnlyList<PollOption> Options)
    {
        public int TotalVotes => Options.Sum(o => o.Votes);
    }

    public record PatrolShiftItem(DateTime Date, string Group, string Area);
}
