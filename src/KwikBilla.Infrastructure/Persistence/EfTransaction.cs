using KwikBilla.Application.Abstractions;
using Microsoft.EntityFrameworkCore.Storage;

namespace KwikBilla.Infrastructure.Persistence
{
    internal class EfTransaction(IDbContextTransaction transaction) : ITransaction
    {
        private readonly IDbContextTransaction _transaction = transaction;

        public Task CommitAsync(CancellationToken ct = default)
            => _transaction.CommitAsync(ct);

        public Task RollbackAsync(CancellationToken ct = default)
            => _transaction.RollbackAsync(ct);

        public ValueTask DisposeAsync()
            => _transaction.DisposeAsync();
    }
}