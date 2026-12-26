using FluentValidation;
using KwikBilla.Application.Abstractions;

namespace KwikBilla.Application.Common.Decorators
{
    public class ValidationDecorator<TRequest, TResponse>(IHandler<TRequest, TResponse> inner, IEnumerable<IValidator<TRequest>> validators) : IHandler<TRequest, TResponse>
    {
        public async Task<TResponse> Handle(TRequest request, CancellationToken ct)
        {
            foreach (var validator in validators)
                await validator.ValidateAndThrowAsync(request, ct);

            return await inner.Handle(request, ct);
        }
    }
}