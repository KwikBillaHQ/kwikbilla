using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace KwikBilla.Application.Business.GetProfile
{
    public class GetBusinessProfileQueryHandler(IAppDbContext db, 
            IOptions<AppSettings> options) :
        IHandler<GetBusinessProfileQuery, ApiResponse<BusinessProfileDto>>
    {
        private readonly string _clientBaseUrl = options.Value.Admin.ClientBaseUrl;

        public async Task<ApiResponse<BusinessProfileDto>> Handle(GetBusinessProfileQuery request, CancellationToken ct)
        {
            var merchant = await db.Merchants
                .FirstOrDefaultAsync(m => m.Id == request.MerchantId, ct) ?? 
                    throw new NotFoundException("Store not found");

            return ApiResponse.Ok(new BusinessProfileDto(
                merchant.BusinessName!, 
                merchant.LogoUrl, 
                $"{_clientBaseUrl}/s/{merchant.PublicId}", 
                merchant.PublicId));
        }
    }
}