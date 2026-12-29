using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Community.Announcements;
using Adita.Varesma.Application.Abstractions.Community.Events;
using Adita.Varesma.Application.Abstractions.Community.Polls;
using Adita.Varesma.Application.Abstractions.Finance.Bills;
using Adita.Varesma.Application.Abstractions.Finance.CashAccounts;
using Adita.Varesma.Application.Abstractions.Finance.Expenses;
using Adita.Varesma.Application.Abstractions.Finance.Payments;
using Adita.Varesma.Application.Abstractions.Inventory.Assets;
using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Application.Abstractions.Inventory.Maintenances;
using Adita.Varesma.Application.Abstractions.Operations.Complaints;
using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Adita.Varesma.Application.Abstractions.Organization;
using Adita.Varesma.Application.Abstractions.Residency.CommitteMembers;
using Adita.Varesma.Application.Abstractions.Residency.Households;
using Adita.Varesma.Application.Abstractions.Residency.Residents;
using Adita.Varesma.Application.Common.Behaviors;
using Adita.Varesma.Application.Community.Announcements;
using Adita.Varesma.Application.Community.Events;
using Adita.Varesma.Application.Community.Polls;
using Adita.Varesma.Application.Finance.Bills;
using Adita.Varesma.Application.Finance.CashAccounts;
using Adita.Varesma.Application.Finance.Expenses;
using Adita.Varesma.Application.Finance.Payments;
using Adita.Varesma.Application.Inventory.Assets;
using Adita.Varesma.Application.Inventory.Loans;
using Adita.Varesma.Application.Inventory.Maintenances;
using Adita.Varesma.Application.Operations.Complaints;
using Adita.Varesma.Application.Operations.Letters;
using Adita.Varesma.Application.Operations.Patrols;
using Adita.Varesma.Application.Organization;
using Adita.Varesma.Application.Residency.ComiteeMembers;
using Adita.Varesma.Application.Residency.Households;
using Adita.Varesma.Application.Residency.Residents;
using Adita.Varesma.Application.Jobs;
using Adita.Varesma.Domain.Community.Announcements;
using Adita.Varesma.Domain.Community.Events;
using Adita.Varesma.Domain.Community.Polls;
using Adita.Varesma.Domain.Finance.Bills;
using Adita.Varesma.Domain.Finance.Expenses;
using Adita.Varesma.Domain.Finance.Payments;
using Adita.Varesma.Domain.Inventory.Assets;
using Adita.Varesma.Domain.Inventory.Loans;
using Adita.Varesma.Domain.Operations.Complaints;
using Adita.Varesma.Domain.Operations.Letters;
using Adita.Varesma.Domain.Operations.Patrols;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Adita.Varesma.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        extension(IServiceCollection services)
        {
           public IApplicationBuilder AddApplication()
            {
                services.AddScoped<IHouseholdManager, HouseholdManager>();
                services.AddScoped<IHouseholdQueryService, HouseholdQueryService>();
                services.AddScoped<IResidentManager, ResidentManager>();
                services.AddScoped<IResidentQueryService, ResidentQueryService>();
                services.AddScoped<ICommitteeMemberManager, CommitteeMemberManager>();
                services.AddScoped<ICommitteeMemberQueryService, CommitteeMemberQueryService>();

                services.AddScoped<ICashAccountManager, CashAccountManager>();
                services.AddScoped<IBillQueryService, BillQueryService>();
                services.AddScoped<IRecurringBillManager, RecurringBillManager>();
                services.AddScoped<IPaymentQueryService, PaymentQueryService>();
                services.AddScoped<IBillManager, BillManager>();
                services.AddScoped<ICashAccountQueryService, CashAccountQueryService>();
                services.AddScoped<IPaymentManager, PaymentManager>();
                services.AddScoped<IPaymentQueryService, PaymentQueryService>();
                services.AddScoped<IExpenseManager, ExpenseManager>();
                services.AddScoped<IExpenseQueryService, ExpenseQueryService>();

                services.AddScoped<IAnnouncementManager, AnnouncementManager>();
                services.AddScoped<IAnnouncementQueryService, AnnouncementQueryService>();
                services.AddScoped<ICommunityEventManager, CommunityEventManager>();
                services.AddScoped<ICommunityEventQueryService, CommunityEventQueryService>();
                services.AddScoped<IPollManager, PollManager>();
                services.AddScoped<IPollQueryService, PollQueryService>();

                services.AddScoped<IComplaintManager, ComplaintManager>();
                services.AddScoped<IComplaintQueryService, ComplaintQueryService>();
                services.AddScoped<IPatrolManager, PatrolManager>();
                services.AddScoped<IPatrolQueryService, PatrolQueryService>();
                services.AddScoped<IAdministrativeLetterManager, AdministrativeLetterManager>();
                services.AddScoped<ILetterQueryService, LetterQueryService>();

                services.AddScoped<IAssetManager, AssetManager>();
                services.AddScoped<IAssetQueryService, AssetQueryService>();
                services.AddScoped<IAssetMaintenanceManager, AssetMaintenanceManager>();
                services.AddScoped<IAssetMaintenanceQueryService, AssetMaintenanceQueryService>();
                services.AddScoped<IAssetLoanManager, AssetLoanManager>();
                services.AddScoped<IAssetLoanQueryService, AssetLoanQueryService>();

                services.AddScoped<INeighborhoodProfileManager, NeighborhoodProfileManager>();
                services.AddScoped<INeighborhoodProfileQueryService, NeighborhoodProfileQueryService>();

                services.AddScoped<IDomainEventHandler<PaymentVerifiedEvent>, PaymentVerifiedEventHandler>();
                services.AddScoped<IDomainEventHandler<ExpenseRecordedEvent>, ExpenseRecordedEventHandler>();

                services.AddScoped<IDomainEventHandler<PaymentVerifiedEvent>, PaymentVerifiedNotificationHandler>();
                services.AddScoped<IDomainEventHandler<PaymentSubmittedEvent>, PaymentSubmittedEventHandler>();
                services.AddScoped<IDomainEventHandler<PaymentRejectedEvent>, PaymentRejectedEventHandler>();
                services.AddScoped<IDomainEventHandler<BillCreatedEvent>, BillCreatedEventHandler>();
                services.AddScoped<IDomainEventHandler<BillOverdueEvent>, BillOverdueEventHandler>();

                services.AddScoped<IDomainEventHandler<AnnouncementPublishedEvent>, AnnouncementPublishedEventHandler>();
                services.AddScoped<IDomainEventHandler<CommunityEventCreatedEvent>, CommunityEventCreatedEventHandler>();
                services.AddScoped<IDomainEventHandler<CommunityEventRescheduledEvent>, CommunityEventRescheduledEventHandler>();
                services.AddScoped<IDomainEventHandler<CommunityEventCanceledEvent>, CommunityEventCanceledEventHandler>();
                services.AddScoped<IDomainEventHandler<PollOpenedEvent>, PollOpenedEventHandler>();
                services.AddScoped<IDomainEventHandler<PollClosedEvent>, PollClosedEventHandler>();

                services.AddScoped<IDomainEventHandler<AssetAddedEvent>, AssetAddedEventHandler>();
                services.AddScoped<IDomainEventHandler<AssetMaintenanceRequiredEvent>, AssetMaintenanceRequiredEventHandler>();
                services.AddScoped<IDomainEventHandler<AssetLoanSubmittedEvent>, AssetLoanSubmittedEventHandler>();
                services.AddScoped<IDomainEventHandler<AssetLoanApprovedEvent>, AssetLoanApprovedEventHandler>();
                services.AddScoped<IDomainEventHandler<AssetLoanRejectedEvent>, AssetLoanRejectedEventHandler>();
                services.AddScoped<IDomainEventHandler<AssetLoanBorrowedEvent>, AssetLoanBorrowedEventHandler>();
                services.AddScoped<IDomainEventHandler<AssetLoanReturnedEvent>, AssetLoanReturnedEventHandler>();
                services.AddScoped<IDomainEventHandler<AssetLoanOverdueEvent>, AssetLoanOverdueEventHandler>();
                services.AddScoped<IDomainEventHandler<AssetLoanCanceledEvent>, AssetLoanCanceledEventHandler>();

                services.AddScoped<IDomainEventHandler<ComplaintSubmittedEvent>, ComplaintSubmittedEventHandler>();
                services.AddScoped<IDomainEventHandler<ComplaintInProgressEvent>, ComplaintInProgressEventHandler>();
                services.AddScoped<IDomainEventHandler<ComplaintResolvedEvent>, ComplaintResolvedEventHandler>();
                services.AddScoped<IDomainEventHandler<ComplaintRejectedEvent>, ComplaintRejectedEventHandler>();
                services.AddScoped<IDomainEventHandler<LetterSubmittedEvent>, LetterSubmittedEventHandler>();
                services.AddScoped<IDomainEventHandler<LetterApprovedEvent>, LetterApprovedEventHandler>();
                services.AddScoped<IDomainEventHandler<LetterRejectedEvent>, LetterRejectedEventHandler>();
                services.AddScoped<IDomainEventHandler<LetterCanceledEvent>, LetterCanceledEventHandler>();
                services.AddScoped<IDomainEventHandler<PatrolScheduledEvent>, PatrolScheduledEventHandler>();
                services.AddScoped<IDomainEventHandler<PatrolMemberAssignedEvent>, PatrolMemberAssignedEventHandler>();
                services.AddScoped<IDomainEventHandler<PatrolMemberRemovedEvent>, PatrolMemberRemovedEventHandler>();
                services.AddScoped<IDomainEventHandler<PatrolScheduleReminderEvent>, PatrolScheduleReminderEventHandler>();

                services.AddScoped<MarkOverdueBillsJob>();
                services.AddScoped<MarkOverdueAssetLoansJob>();
                services.AddScoped<SendPatrolRemindersJob>();

                var assembly = Assembly.GetExecutingAssembly();

                services.AddValidatorsFromAssembly(assembly);

                services.AddMediatR(cfg =>
                {
                    cfg.RegisterServicesFromAssembly(assembly);
                    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
                });

                return new ApplicationBuilder(services);
            }
        }
    }
}
