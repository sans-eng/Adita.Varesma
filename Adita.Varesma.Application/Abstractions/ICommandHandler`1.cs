using MediatR;

namespace Adita.Varesma.Application.Abstractions
{
    public interface ICommandHandler<T> : IRequestHandler<T>
        where T : IRequest;
}
