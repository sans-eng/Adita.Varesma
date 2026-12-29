using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Application.Abstractions.Community.Polls;
using Adita.Varesma.Application.Abstractions.Inventory.Loans;
using Adita.Varesma.Application.Abstractions.Operations.Letters;
using Adita.Varesma.Application.Abstractions.Operations.Patrols;
using Microsoft.Extensions.DependencyInjection;

namespace Adita.Varesma.Application
{
    internal sealed class ApplicationBuilder(IServiceCollection services) : IApplicationBuilder
    {
        #region Public Properties
        public IServiceCollection Services { get; } = services;
        #endregion Public Properties

        #region Public Methods
        public IApplicationBuilder UseGenericRepository(Type repositoryImplementationType)
        {
            if (!repositoryImplementationType.IsGenericTypeDefinition)
            {
                throw new ArgumentException(
                    "The repository should be an open generic type definition (example: typeof(EfRepository<>)).",
                    nameof(repositoryImplementationType));
            }

            var implementsIRepository = repositoryImplementationType
                .GetInterfaces()
                .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRepository<>));

            if (!implementsIRepository)
            {
                throw new ArgumentException(
                    $"The type '{repositoryImplementationType.Name}' must implement IRepository<>.",
                    nameof(repositoryImplementationType));
            }

            Services.AddScoped(typeof(IRepository<>), repositoryImplementationType);
            return this;
        }
        public IApplicationBuilder UseUnitOfWork<TUnitOfWork>() where TUnitOfWork : class, IUnitOfWork
        {
            Services.AddScoped<IUnitOfWork, TUnitOfWork>();
            return this;
        }
        public IApplicationBuilder UseDomainEventDispatcher<TDispatcher>() where TDispatcher : class, IDomainEventDispatcher
        {
            Services.AddScoped<IDomainEventDispatcher, TDispatcher>();
            return this;
        }
        public IApplicationBuilder UseCurrentUser<TCurrentUser>() where TCurrentUser : class, ICurrentUser
        {
            Services.AddScoped<ICurrentUser, TCurrentUser>();
            return this;
        }
        public IApplicationBuilder UseLetterTemplateProvider<TProvider>() where TProvider : class, ILetterTemplateProvider
        {
            Services.AddScoped<ILetterTemplateProvider, TProvider>();
            return this;
        }

        public IApplicationBuilder AddPollRepository<TRepository>() where TRepository : class, IPollRepository
        {
            Services.AddScoped<IPollRepository, TRepository>();
            return this;
        }
        public IApplicationBuilder AddPatrolScheduleRepository<TRepository>() where TRepository : class, IPatrolScheduleRepository
        {
            Services.AddScoped<IPatrolScheduleRepository, TRepository>();
            return this;
        }
        public IApplicationBuilder AddAssetLoanRepository<TRepository>() where TRepository : class, IAssetLoanRepository
        {
            Services.AddScoped<IAssetLoanRepository, TRepository>();
            return this;
        }
        #endregion Public Methods
    }
}
