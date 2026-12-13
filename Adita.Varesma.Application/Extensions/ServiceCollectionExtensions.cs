using Adita.Varesma.Application.Abstractions;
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
                services.AddScoped<HouseholdManager>();
                services.AddScoped<ResidentManager>();

                services.AddScoped<CashAccountManager>();
                services.AddScoped<RecurringBillManager>();
                services.AddScoped<BillManager>();
                services.AddScoped<PaymentManager>();
                services.AddScoped<ExpenseManager>();

                services.AddScoped<AnnouncementManager>();
                services.AddScoped<CommunityEventManager>();
                services.AddScoped<PollManager>();

                services.AddScoped<ComplaintManager>();
                services.AddScoped<PatrolManager>();
                services.AddScoped<AdministrativeLetterManager>();

                services.AddScoped<AssetManager>();
                services.AddScoped<AssetMaintenanceManager>();
                services.AddScoped<AssetLoanManager>();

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
