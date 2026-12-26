using KwikBilla.Application.Abstractions;

namespace KwikBilla.Infrastructure.Persistence
{
    internal class UnitOfWork(KwikBillaDbContext context) : IUnitOfWork
    {
        private readonly KwikBillaDbContext _context = context;

        public async Task<ITransaction> BeginTransactionAsync(CancellationToken ct = default)
        {
            var transaction = await _context.Database.BeginTransactionAsync(ct);
            return new EfTransaction(transaction);
        }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
            => _context.SaveChangesAsync(ct);
    }
}