namespace KwikBilla.Application.Abstractions
{
    public interface IHandler<TRequest, TResponse>
    {
        Task<TResponse> Handle(TRequest request, CancellationToken ct);
    }
}