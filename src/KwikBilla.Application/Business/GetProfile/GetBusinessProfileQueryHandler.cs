using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Business.GetProfile
{
    public class GetBusinessProfileQueryHandler(IAppDbContext db) :
        IHandler<GetBusinessProfileQuery, ApiResponse<BusinessProfileDto>>
    {
        public async Task<ApiResponse<BusinessProfileDto>> Handle(GetBusinessProfileQuery request, CancellationToken ct)
        {
            var merchant = await db.Merchants
                .FirstOrDefaultAsync(m => m.Id == request.MerchantId, ct) ?? 
                    throw new NotFoundException("Store not found");

            return ApiResponse.Ok(new BusinessProfileDto(merchant.BusinessName!, merchant.LogoUrl));
        }
    }
}