using Adita.Varesma.Domain.Abstractions;
using Adita.Varesma.Domain.Community.Announcements;
using Adita.Varesma.Domain.Community.Events;
using Adita.Varesma.Domain.Community.Polls;
using Adita.Varesma.Domain.Finance.Bills;
using Adita.Varesma.Domain.Finance.CashAccounts;
using Adita.Varesma.Domain.Finance.Expenses;
using Adita.Varesma.Domain.Finance.Payments;
using Adita.Varesma.Domain.Inventory.Assets;
using Adita.Varesma.Domain.Inventory.Loans;
using Adita.Varesma.Domain.Inventory.Maintenances;
using Adita.Varesma.Domain.Notifications;
using Adita.Varesma.Domain.Operations.Complaints;
using Adita.Varesma.Domain.Operations.Letters;
using Adita.Varesma.Domain.Operations.Patrols;
using Adita.Varesma.Domain.Organization;
using Adita.Varesma.Domain.Residency;
using Adita.Varesma.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Adita.Varesma.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options)
{
    #region Public Properties

    public DbSet<Household> Households => Set<Household>();
    public DbSet<Resident> Residents => Set<Resident>();
    public DbSet<CommitteeMember> CommitteeMembers => Set<CommitteeMember>();

    public DbSet<Bill> Bills => Set<Bill>();
    public DbSet<RecurringBill> RecurringBills => Set<RecurringBill>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<CashAccount> CashAccounts => Set<CashAccount>();
    public DbSet<CashBookEntry> CashBookEntries => Set<CashBookEntry>();
    public DbSet<Expense> Expenses => Set<Expense>();

    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<CommunityEvent> CommunityEvents => Set<CommunityEvent>();
    public DbSet<Poll> Polls => Set<Poll>();
    public DbSet<PollVote> PollVotes => Set<PollVote>();

    public DbSet<Complaint> Complaints => Set<Complaint>();
    public DbSet<AdministrativeLetter> AdministrativeLetters => Set<AdministrativeLetter>();
    public DbSet<PatrolSchedule> PatrolSchedules => Set<PatrolSchedule>();

    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<AssetLoan> AssetLoans => Set<AssetLoan>();
    public DbSet<AssetMaintenance> AssetMaintenances => Set<AssetMaintenance>();

    public DbSet<NeighborhoodProfile> NeighborhoodProfiles => Set<NeighborhoodProfile>();

    public DbSet<WebPushSubscription> WebPushSubscriptions => Set<WebPushSubscription>();

    #endregion Public Properties

    #region Protected Methods

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes().ToList())
        {
            if (typeof(IHasDomainEvents).IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType).Ignore(nameof(IHasDomainEvents.DomainEvents));
            }

            // Id Guid selalu di-assign oleh domain (Guid.CreateVersion7), bukan oleh database.
            // Tanpa ini EF menganggap child baru dengan key terisi sebagai Modified, bukan Added.
            // Hanya entity domain; key milik Identity dibiarkan default.
            if (!IsDomainEntity(entityType.ClrType))
                continue;

            var key = entityType.FindPrimaryKey();
            if (key is { Properties.Count: 1 } && key.Properties[0].ClrType == typeof(Guid))
            {
                key.Properties[0].ValueGenerated = ValueGenerated.Never;
            }
        }
    }

    #endregion Protected Methods

    #region Private Methods

    private static bool IsDomainEntity(Type type) =>
        type.Namespace?.StartsWith("Microsoft.AspNetCore.Identity", StringComparison.Ordinal) != true
        && type != typeof(ApplicationUser)
        && type != typeof(ApplicationRole);

    #endregion Private Methods
}
