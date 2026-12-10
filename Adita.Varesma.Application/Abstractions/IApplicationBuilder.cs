using Adita.Varesma.Application.Abstractions.Community.Polls;
using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Adita.Varesma.Application.Households;
using Microsoft.Extensions.DependencyInjection;

namespace Adita.Varesma.Application.Abstractions
{
    public interface IApplicationBuilder
    {
        #region Properties

        IServiceCollection Services { get; }

        #endregion Properties

        #region Methods

        IApplicationBuilder UseGenericRepository(Type repositoryImplementationType);
        IApplicationBuilder UseUnitOfWork<TUnitOfWork>() where TUnitOfWork : class, IUnitOfWork;
        IApplicationBuilder UseDomainEventDispatcher<TDispatcher>() where TDispatcher : class, IDomainEventDispatcher;
        IApplicationBuilder UseCurrentUser<TCurrentUser>() where TCurrentUser : class, ICurrentUser;
        IApplicationBuilder UseLetterTemplateProvider<TProvider>() where TProvider : class, ILetterTemplateProvider;

        IApplicationBuilder AddPollRepository<TRepository>() where TRepository : class, IPollRepository;
        IApplicationBuilder AddPatrolScheduleRepository<TRepository>() where TRepository : class, IPatrolScheduleRepository;
        IApplicationBuilder AddssetLoanRepository<TRepository>() where TRepository : class, IAssetLoanRepository;
        #endregion Methods
    }
}
