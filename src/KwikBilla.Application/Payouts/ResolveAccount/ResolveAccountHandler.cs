using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Models.Paystack;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common;

namespace KwikBilla.Application.Payouts.ResolveAccount
{
    public class ResolveAccountHandler(IPaystackClient paystack) : IHandler<ResolveAccountQuery, ApiResponse<ResolvedAccount>>
    {
        public async Task<ApiResponse<ResolvedAccount>> Handle(ResolveAccountQuery query, CancellationToken ct)
        {
            var response = await paystack.ResolveAccountAsync(new PaystackAccountQuery
            {
                AccountNumber = query.AccountNumber,
                BankCode = query.BankCode,
            }, ct);

            if (!response.Success || response.Data is null)
                throw new ExternalServiceException(response.Message);

            return ApiResponse.Ok(new ResolvedAccount(response.Data!.Name));
        }
    }
}