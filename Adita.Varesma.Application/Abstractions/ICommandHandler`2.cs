using MediatR;

namespace Adita.Varesma.Application.Abstractions
{
    public interface ICommandHandler<T, TResult> : IRequestHandler<T, TResult>
        where T : IRequest<TResult>;
}
