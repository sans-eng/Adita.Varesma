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
using Adita.Varesma.Domain.Finance.Expenses;
using Adita.Varesma.Domain.Finance.Payments;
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
