using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common;

namespace KwikBilla.Application.Payouts.GetBanks
{
    public class GetBanksHandler(IPaystackClient paystack) : IHandler<GetBanksQuery, ApiResponse<List<BankDto>>>
    {
        public async Task<ApiResponse<List<BankDto>>> Handle(GetBanksQuery request, CancellationToken ct)
        {
            var response = await paystack.GetBanksAsync(ct);
            if (!response.Success)
                throw new ExternalServiceException(response.Message);

            var data = response.Data!
                .Select(b => new BankDto(b.Code, b.Name))
                .ToList();

            return ApiResponse.Ok(data);
        }
    }
}