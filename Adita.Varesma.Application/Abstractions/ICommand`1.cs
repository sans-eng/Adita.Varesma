using MediatR;

namespace Adita.Varesma.Application.Abstractions
{
    public interface ICommand<T> : IRequest<T>;
}
