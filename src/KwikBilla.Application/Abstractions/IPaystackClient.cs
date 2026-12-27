using KwikBilla.Application.Common.Models.Paystack;
using KwikBilla.Application.Common.Response;

namespace KwikBilla.Application.Abstractions
{
    public interface IPaystackClient
    {
        Task<ApiResponse<PaystackChargeResult>> ChargeAsync(PaystackChargeRequest request, CancellationToken token);
        Task<ApiResponse<PaystackSubaccountData>> CreateSubaccountAsync(string businessName, string bankCode, string accountNumber, CancellationToken ct);
        Task<ApiResponse<List<PaystackBank>>> GetBanksAsync(CancellationToken cancellationToken);
        Task<ApiResponse<PaystackAccountData>> ResolveAccountAsync(PaystackAccountQuery request, CancellationToken token);
    }
}